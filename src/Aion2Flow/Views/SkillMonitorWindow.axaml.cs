using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Cloris.Aion2Flow.Services.Overlay;
using Cloris.Aion2Flow.Services;
using Cloris.Aion2Flow.Services.Settings;
using Cloris.Aion2Flow.ViewModels;
using CommunityToolkit.Mvvm.DependencyInjection;

namespace Cloris.Aion2Flow.Views;

public partial class SkillMonitorWindow : Window
{
    private readonly AvaloniaFrameClockService _frameClock;
    private readonly LocalizationService _localization;
    private readonly UiScaleService _uiScale;
    private readonly SettingsService _settingsService;
    private readonly DispatcherTimer _persistGeometryTimer;
    private INotifyCollectionChanged? _subscribedSkillRows;
    private bool _frameClockAttached;
    private bool _geometryPersistenceAttached;
    private bool _isResizingWidth;
    private bool _autoHeightRefreshQueued;
    private int _resizeStartScreenX;
    private double _resizeStartWidth;
    private double _observedWidth;

    public void SetAppFocusPresentation(bool appFocused)
    {
        MonitorRoot.Classes.Set("unfocused", !appFocused);
        MonitorRoot.Classes.Set("interactive", appFocused);
        if (!appFocused && _isResizingWidth)
            EndWidthResize(null);

        NativeOverlayWindowStyles.SetInputTransparent(this, !appFocused);
    }

    public new SkillMonitorViewModel DataContext
    {
        get => (SkillMonitorViewModel)base.DataContext!;
        set => base.DataContext = value;
    }

    public SkillMonitorWindow()
        : this(
            Ioc.Default.GetRequiredService<AvaloniaFrameClockService>(),
            Ioc.Default.GetRequiredService<LocalizationService>(),
            Ioc.Default.GetRequiredService<UiScaleService>(),
            Ioc.Default.GetRequiredService<SettingsService>())
    {
    }

    public SkillMonitorWindow(SkillMonitorViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    internal SkillMonitorWindow(
        SkillMonitorViewModel viewModel,
        AvaloniaFrameClockService frameClock,
        LocalizationService localization,
        UiScaleService uiScale,
        SettingsService settingsService)
        : this(frameClock, localization, uiScale, settingsService)
    {
        DataContext = viewModel;
    }

    private SkillMonitorWindow(
        AvaloniaFrameClockService frameClock,
        LocalizationService localization,
        UiScaleService uiScale,
        SettingsService settingsService)
    {
        _frameClock = frameClock;
        _localization = localization;
        _uiScale = uiScale;
        _settingsService = settingsService;
        _persistGeometryTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        _persistGeometryTimer.Tick += PersistGeometryTimerTick;
        InitializeComponent();
        _localization.LanguageChanged += OnLanguageChanged;
        RefreshLocalizedText();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        RestoreGeometry();
        _uiScale.RegisterWindow(this, () => _settingsService.Current.SkillMonitorScalePercent);
        AttachGeometryPersistence();
        ScheduleAutoHeightRefresh();
        if (_frameClockAttached)
            return;

        _frameClockAttached = true;
        _frameClock.Frame += OnAnimationFrame;
        _frameClock.Attach(this);
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        EndWidthResize(null);
        PersistWindowGeometry();
        _persistGeometryTimer.Stop();
        base.OnClosing(e);
    }

    protected override void OnClosed(EventArgs e)
    {
        _localization.LanguageChanged -= OnLanguageChanged;
        ScalingChanged -= OnWindowScalingChanged;
        DetachSkillRowsSubscription();
        if (_frameClockAttached)
        {
            _frameClock.Frame -= OnAnimationFrame;
            _frameClock.Detach(this);
            _frameClockAttached = false;
        }

        base.OnClosed(e);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        AttachSkillRowsSubscription(base.DataContext as SkillMonitorViewModel);
        ScheduleAutoHeightRefresh();
    }

    private void OnAnimationFrame(object? sender, AvaloniaFrameEventArgs e) => DataContext.ProcessUiFrame();

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalizedText();

    private void RefreshLocalizedText() => MonitorInteractionTitle.Text = _localization["SkillMonitor_Title"];

    private void AttachSkillRowsSubscription(SkillMonitorViewModel? viewModel)
    {
        if (ReferenceEquals(_subscribedSkillRows, viewModel?.SkillRows))
            return;

        DetachSkillRowsSubscription();
        if (viewModel?.SkillRows is { } rows)
        {
            rows.CollectionChanged += OnSkillRowsCollectionChanged;
            _subscribedSkillRows = rows;
        }
    }

    private void DetachSkillRowsSubscription()
    {
        if (_subscribedSkillRows is null)
            return;

        _subscribedSkillRows.CollectionChanged -= OnSkillRowsCollectionChanged;
        _subscribedSkillRows = null;
    }

    private void OnSkillRowsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => ScheduleAutoHeightRefresh();

    private void DragWindow(object? sender, PointerPressedEventArgs e)
    {
        if (_isResizingWidth)
            return;

        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            e.Handled = true;
            BeginMoveDrag(e);
            ScheduleAutoHeightRefresh();
        }
    }

    private void ResizeGripPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        e.Handled = true;
        _isResizingWidth = true;
        _resizeStartScreenX = this.PointToScreen(e.GetPosition(this)).X;
        _resizeStartWidth = ResolveWindowWidth();
        e.Pointer.Capture(sender as IInputElement);
    }

    private void ResizeGripPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_isResizingWidth)
            return;

        e.Handled = true;
        var scaling = RenderScaling > 0d ? RenderScaling : 1d;
        var currentScreenX = this.PointToScreen(e.GetPosition(this)).X;
        var deltaDip = (currentScreenX - _resizeStartScreenX) / scaling;
        var scale = _uiScale.GetWindowScale(this);
        var minWidth = Math.Max(MinWidth, 100d * scale);
        var maxWidth = Math.Max(minWidth, 4_096d * scale);
        var nextWidth = Math.Clamp(Math.Round(_resizeStartWidth + deltaDip), minWidth, maxWidth);
        if (Math.Abs(nextWidth - Width) >= 0.5d)
        {
            Width = nextWidth;
            RefreshAutoHeight();
        }
    }

    private void ResizeGripPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_isResizingWidth)
            return;

        e.Handled = true;
        EndWidthResize(e.Pointer);
    }

    private void ResizeGripPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
        => EndWidthResize(e.Pointer);

    private void EndWidthResize(IPointer? pointer)
    {
        if (!_isResizingWidth)
            return;

        _isResizingWidth = false;
        if (pointer?.Captured is not null)
            pointer.Capture(null);

        _observedWidth = ResolveWindowWidth();
        _uiScale.UpdateWindowBaseSize(this);
        ScheduleGeometryPersistence();
        ScheduleAutoHeightRefresh();
    }

    private void RestoreGeometry()
    {
        var settings = _settingsService.Current;
        var width = Math.Max(MinWidth, settings.SkillMonitorWidth);
        Width = width;

        if (settings.SkillMonitorPosition is { } position)
        {
            Position = new PixelPoint(position.X, position.Y);
            return;
        }

        var referenceWindow = Owner as Window ?? this;
        var screen = Screens.ScreenFromWindow(referenceWindow) ?? Screens.Primary;
        if (screen is null)
            return;

        var workArea = screen.WorkingArea;
        var renderScaling = RenderScaling > 0d ? RenderScaling : 1d;
        var monitorScale = Math.Clamp(settings.SkillMonitorScalePercent, 50, 200) / 100d;
        var estimatedPixelWidth = (int)Math.Round(width * renderScaling * monitorScale);
        var defaultX = workArea.X + Math.Max(0, (workArea.Width - estimatedPixelWidth) / 2);
        var defaultY = workArea.Y + (int)Math.Round(workArea.Height * 0.70d);
        var clampedX = Math.Clamp(defaultX, workArea.X, Math.Max(workArea.X, workArea.Right - Math.Max(100, estimatedPixelWidth)));
        var clampedY = Math.Clamp(defaultY, workArea.Y, Math.Max(workArea.Y, workArea.Bottom - 120));
        Position = new PixelPoint(clampedX, clampedY);
    }

    private void AttachGeometryPersistence()
    {
        if (_geometryPersistenceAttached)
            return;

        _geometryPersistenceAttached = true;
        _observedWidth = ResolveWindowWidth();
        PositionChanged += (_, _) => ScheduleGeometryPersistence();
        ScalingChanged += OnWindowScalingChanged;
        SizeChanged += WindowSizeChanged;
    }

    private void OnWindowScalingChanged(object? sender, EventArgs e)
        => ScheduleAutoHeightRefresh();

    private void WindowSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (!_isResizingWidth)
            _uiScale.UpdateWindowBaseSize(this);

        if (SizeToContent != SizeToContent.Height || double.IsFinite(Height))
            ScheduleAutoHeightRefresh();

        var width = ResolveWindowWidth();
        if (!double.IsFinite(width) || width <= 0d || Math.Abs(width - _observedWidth) <= 0.5d)
            return;

        _observedWidth = width;
        ScheduleAutoHeightRefresh();
        if (!_isResizingWidth)
            ScheduleGeometryPersistence();
    }

    private void ScheduleAutoHeightRefresh()
    {
        if (_autoHeightRefreshQueued || WindowState == WindowState.Minimized)
            return;

        _autoHeightRefreshQueued = true;
        Dispatcher.UIThread.Post(RefreshAutoHeight, DispatcherPriority.Loaded);
    }

    private void RefreshAutoHeight()
    {
        _autoHeightRefreshQueued = false;
        if (WindowState == WindowState.Minimized || PlatformImpl is null)
            return;

        if (double.IsFinite(Height))
            ClearValue(HeightProperty);

        if (SizeToContent != SizeToContent.Height)
            SizeToContent = SizeToContent.Height;

        InvalidateMeasure();
        InvalidateArrange();
        MonitorRoot.InvalidateMeasure();
        MonitorRoot.InvalidateArrange();

        if (Content is not Control content)
            return;

        content.InvalidateMeasure();
        content.InvalidateArrange();
        var width = ResolveWindowWidth();
        var measureWidth = double.IsFinite(width) && width > 0d ? width : double.PositiveInfinity;
        content.Measure(new Size(measureWidth, double.PositiveInfinity));

        var desiredHeight = content.DesiredSize.Height;
        if (!double.IsFinite(desiredHeight) || desiredHeight <= 0d)
            return;

        if (double.IsFinite(MinHeight) && MinHeight > 0d)
            desiredHeight = Math.Max(MinHeight, desiredHeight);
        if (double.IsFinite(MaxHeight) && MaxHeight > 0d)
            desiredHeight = Math.Min(MaxHeight, desiredHeight);

        if (double.IsFinite(measureWidth) && Math.Abs(Bounds.Height - desiredHeight) > 0.5d)
        {
            SizeToContent = SizeToContent.Manual;
            Height = desiredHeight;
            SizeToContent = SizeToContent.Height;
            ClearValue(HeightProperty);
        }
    }

    private void ScheduleGeometryPersistence()
    {
        _persistGeometryTimer.Stop();
        _persistGeometryTimer.Start();
    }

    private void PersistGeometryTimerTick(object? sender, EventArgs e)
    {
        _persistGeometryTimer.Stop();
        PersistWindowGeometry();
    }

    private void PersistWindowGeometry()
    {
        if (!_geometryPersistenceAttached)
            return;

        var scale = _uiScale.GetWindowScale(this);
        var windowWidth = ResolveWindowWidth();
        if (!double.IsFinite(scale) || scale <= 0d || !double.IsFinite(windowWidth))
            return;

        var width = (int)Math.Round(windowWidth / scale, MidpointRounding.AwayFromZero);
        if (width <= 0)
            return;

        _settingsService.Update(settings =>
        {
            settings.SkillMonitorPosition = new System.Drawing.Point(Position.X, Position.Y);
            settings.SkillMonitorWidth = width;
        });
    }

    private double ResolveWindowWidth()
        => double.IsFinite(Width) && Width > 0d
            ? Width
            : Bounds.Width;
}
