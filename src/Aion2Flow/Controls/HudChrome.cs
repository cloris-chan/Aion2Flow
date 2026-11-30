using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Cloris.Aion2Flow.Controls;

public sealed class HudChrome
{
    private HudChrome()
    {
    }

    public static readonly AttachedProperty<Geometry?> IconProperty =
        AvaloniaProperty.RegisterAttached<HudChrome, Control, Geometry?>("Icon");

    public static Geometry? GetIcon(Control control) => control.GetValue(IconProperty);

    public static void SetIcon(Control control, Geometry? value) => control.SetValue(IconProperty, value);
}
