using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Cloris.Aion2Flow.Controls;

public sealed class HudFrameOverlay : Control
{
    public static readonly StyledProperty<IBrush?> CornerBrushProperty =
        AvaloniaProperty.Register<HudFrameOverlay, IBrush?>(nameof(CornerBrush));

    public static readonly StyledProperty<IBrush?> TopAccentBrushProperty =
        AvaloniaProperty.Register<HudFrameOverlay, IBrush?>(nameof(TopAccentBrush));

    public static readonly StyledProperty<double> CornerLengthProperty =
        AvaloniaProperty.Register<HudFrameOverlay, double>(nameof(CornerLength), 8d);

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<HudFrameOverlay, double>(nameof(StrokeThickness), 1.25d);

    public static readonly StyledProperty<bool> ShowBottomCornersProperty =
        AvaloniaProperty.Register<HudFrameOverlay, bool>(nameof(ShowBottomCorners), true);

    private IPen? _cornerPen;
    private IBrush? _cachedCornerBrush;
    private double _cachedStrokeThickness;

    static HudFrameOverlay()
    {
        AffectsRender<HudFrameOverlay>(
            CornerBrushProperty,
            TopAccentBrushProperty,
            CornerLengthProperty,
            StrokeThicknessProperty,
            ShowBottomCornersProperty);
    }

    public HudFrameOverlay()
    {
        IsHitTestVisible = false;
    }

    public IBrush? CornerBrush
    {
        get => GetValue(CornerBrushProperty);
        set => SetValue(CornerBrushProperty, value);
    }

    public IBrush? TopAccentBrush
    {
        get => GetValue(TopAccentBrushProperty);
        set => SetValue(TopAccentBrushProperty, value);
    }

    public double CornerLength
    {
        get => GetValue(CornerLengthProperty);
        set => SetValue(CornerLengthProperty, value);
    }

    public double StrokeThickness
    {
        get => GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    public bool ShowBottomCorners
    {
        get => GetValue(ShowBottomCornersProperty);
        set => SetValue(ShowBottomCornersProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var width = Bounds.Width;
        var height = Bounds.Height;
        if (width <= 1d || height <= 1d)
            return;

        if (TopAccentBrush is { } topAccent)
            context.FillRectangle(topAccent, new Rect(0d, 0d, width, 1d));

        var cornerBrush = CornerBrush;
        var thickness = double.IsFinite(StrokeThickness) ? Math.Max(0d, StrokeThickness) : 0d;
        var cornerLength = double.IsFinite(CornerLength) ? Math.Max(0d, CornerLength) : 0d;
        if (cornerBrush is null || thickness <= 0d || cornerLength <= 0d)
            return;

        var lenX = Math.Min(cornerLength, width * 0.4d);
        var lenY = Math.Min(cornerLength, height * 0.4d);
        var half = thickness * 0.5d;
        var pen = GetCornerPen(cornerBrush, thickness);

        var left = half;
        var top = half;
        var right = width - half;
        var bottom = height - half;

        context.DrawLine(pen, new Point(left, top + lenY), new Point(left, top));
        context.DrawLine(pen, new Point(left, top), new Point(left + lenX, top));

        context.DrawLine(pen, new Point(right - lenX, top), new Point(right, top));
        context.DrawLine(pen, new Point(right, top), new Point(right, top + lenY));

        if (!ShowBottomCorners)
            return;

        context.DrawLine(pen, new Point(left, bottom - lenY), new Point(left, bottom));
        context.DrawLine(pen, new Point(left, bottom), new Point(left + lenX, bottom));

        context.DrawLine(pen, new Point(right - lenX, bottom), new Point(right, bottom));
        context.DrawLine(pen, new Point(right, bottom), new Point(right, bottom - lenY));
    }

    private IPen GetCornerPen(IBrush brush, double thickness)
    {
        if (_cornerPen is not null &&
            ReferenceEquals(_cachedCornerBrush, brush) &&
            Math.Abs(_cachedStrokeThickness - thickness) <= double.Epsilon)
        {
            return _cornerPen;
        }

        _cachedCornerBrush = brush;
        _cachedStrokeThickness = thickness;
        _cornerPen = new Pen(brush, thickness, lineCap: PenLineCap.Square, lineJoin: PenLineJoin.Miter);
        return _cornerPen;
    }
}
