using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Cloris.Aion2Flow.Views;

public partial class CombatantDetailsView : UserControl
{
    public CombatantDetailsView()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void DirectionTabClicked(object? sender, RoutedEventArgs e)
    {
        if (this.FindControl<ScrollViewer>("ContentScroller") is { } scroller)
            scroller.Offset = default;
    }

    private void JumpToSection(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { Tag: string sectionName })
            return;

        if (this.FindControl<ScrollViewer>("ContentScroller") is not { } scroller ||
            this.FindControl<Grid>("DirectionContentHost") is not { } contentHost)
        {
            return;
        }

        var outgoing = this.FindControl<CombatDirectionDetailView>("OutgoingDetailView");
        var incoming = this.FindControl<CombatDirectionDetailView>("IncomingDetailView");
        var activeDetail = outgoing?.Parent is Control { IsVisible: true } ? outgoing
            : incoming?.Parent is Control { IsVisible: true } ? incoming
            : outgoing;

        if (activeDetail?.FindControl<Control>(sectionName) is not { } target)
            return;

        if (target.TranslatePoint(default, contentHost) is { } position)
            scroller.Offset = new Vector(scroller.Offset.X, Math.Max(0d, position.Y));
    }
}
