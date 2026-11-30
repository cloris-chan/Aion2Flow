using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Threading;
using Cloris.Aion2Flow.Capture;
using Cloris.Aion2Flow.Services;
using Cloris.Aion2Flow.Services.Settings;
using Cloris.Aion2Flow.ViewModels;
using Cloris.Aion2Flow.Views;

namespace Cloris.Aion2Flow.Tests.App;

[Collection(AvaloniaTestCollection.Name)]
public sealed class SkillMonitorWindowTests
{
    [Fact]
    public void WidthNarrowingAndSkillRowChangesUpdateHeightAutomatically()
    {
        AvaloniaTestHost.Run(() =>
        {
            var (localization, _) = ViewTestServices.Get();
            var filePath = Path.Combine(Path.GetTempPath(), "Aion2Flow.Tests", $"{Guid.NewGuid():N}.json");
            var settings = new SettingsService(filePath);
            settings.Update(s =>
            {
                s.SkillMonitorWidth = 680;
                s.SkillMonitorScalePercent = 100;
            });

            var language = new LanguageService();
            language.SetLanguage(LanguageService.TraditionalChinese);
            using var clientSettings = new ClientSettingsService(settings, language);
            using var resources = new GameResourceService(clientSettings);
            using var uiScale = new UiScaleService(settings);
            using var frameClock = new AvaloniaFrameClockService();
            var ports = new ProcessPortDiscoveryService();
            var capture = new WinDivertCaptureService(ports);
            var viewModel = new SkillMonitorViewModel(capture, resources, localization, settings);

            var window = new SkillMonitorWindow(viewModel, frameClock, localization, uiScale, settings);
            window.SetAppFocusPresentation(true);

            try
            {
                window.Show();
                frameClock.Detach(window);
                for (var i = 0; i < 6; i++)
                {
                    var slotData = new SkillMonitorSkillSlotData(
                        1000 + i, null, $"Skill {i + 1}", 50, true, "5.0s", 0, string.Empty, false, null, string.Empty, false, 0);
                    viewModel.SkillRows.Add(new SkillMonitorSkillSlot(in slotData));
                }
                Dispatcher.UIThread.RunJobs();

                var initialHeight = window.Bounds.Height;
                Assert.True(initialHeight > 100d, $"Expected 1-row monitor height > 100, got {initialHeight}");
                Assert.Equal(SizeToContent.Height, window.SizeToContent);

                window.Width = 220;
                Dispatcher.UIThread.RunJobs();

                var wrappedHeight = window.Bounds.Height;
                Assert.Equal(SizeToContent.Height, window.SizeToContent);
                Assert.True(double.IsNaN(window.Height));
                Assert.True(wrappedHeight > initialHeight + 80d, $"Expected wrapped height > {initialHeight + 80d}, got {wrappedHeight}");

                uiScale.RefreshWindow(window);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(SizeToContent.Height, window.SizeToContent);
                Assert.True(double.IsNaN(window.Height));
                Assert.True(window.Bounds.Height > initialHeight + 80d);

                window.Width = 680;
                Dispatcher.UIThread.RunJobs();
                Assert.InRange(window.Bounds.Height, initialHeight - 4d, initialHeight + 4d);

                window.Width = 220;
                Dispatcher.UIThread.RunJobs();
                Assert.True(window.Bounds.Height > initialHeight + 80d);

                while (viewModel.SkillRows.Count > 2)
                    viewModel.SkillRows.RemoveAt(viewModel.SkillRows.Count - 1);
                Dispatcher.UIThread.RunJobs();

                Assert.InRange(window.Bounds.Height, initialHeight - 4d, initialHeight + 4d);
            }
            finally
            {
                if (window.IsVisible)
                    window.Close();
                Dispatcher.UIThread.RunJobs();
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
        });
    }

    [Fact]
    public void FocusPresentationTransitionsOpacityWithoutTogglingCanResizeOrTransparentBrushTransition()
    {
        AvaloniaTestHost.Run(() =>
        {
            var (localization, _) = ViewTestServices.Get();
            var filePath = Path.Combine(Path.GetTempPath(), "Aion2Flow.Tests", $"{Guid.NewGuid():N}.json");
            var settings = new SettingsService(filePath);
            var language = new LanguageService();
            using var clientSettings = new ClientSettingsService(settings, language);
            using var resources = new GameResourceService(clientSettings);
            using var uiScale = new UiScaleService(settings);
            using var frameClock = new AvaloniaFrameClockService();
            var ports = new ProcessPortDiscoveryService();
            var capture = new WinDivertCaptureService(ports);
            var viewModel = new SkillMonitorViewModel(capture, resources, localization, settings);

            var window = new SkillMonitorWindow(viewModel, frameClock, localization, uiScale, settings);
            try
            {
                var root = window.FindControl<Border>("MonitorRoot")!;
                var backdrop = window.FindControl<Border>("MonitorChromeBackdrop")!;

                Assert.DoesNotContain(root.Transitions ?? [], static t => t is BrushTransition);
                Assert.False(backdrop.IsHitTestVisible);

                window.SetAppFocusPresentation(true);
                Assert.False(window.CanResize);
                Assert.Contains("interactive", root.Classes);
                Assert.DoesNotContain("unfocused", root.Classes);
                Assert.Equal(1d, backdrop.Opacity, 2);

                window.SetAppFocusPresentation(false);
                Assert.False(window.CanResize);
                Assert.Contains("unfocused", root.Classes);
                Assert.DoesNotContain("interactive", root.Classes);
            }
            finally
            {
                if (window.IsVisible)
                    window.Close();
                Dispatcher.UIThread.RunJobs();
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
        });
    }
}
