using System.Windows;
using System.Windows.Controls;
using VolocyNazad.Wpf.DependencyProperties;

namespace AddinManager.Styling.Wpf.Controls;

/// <summary>
/// Иконка из общего словаря <c>Resources/Icons.xaml</c>: вид задаётся <see cref="Kind"/>
/// (шаблон подтягивается по ключу <c>Icon.{Kind}</c>), цвет — через обычный
/// <c>Foreground</c> носителя. Неизвестному виду соответствует заметный placeholder
/// <c>Icon.Fallback</c>, а не пустое место: опечатку в Kind видно сразу.
/// </summary>
[GenerateDependencyProperty<PackIconKind>(
    "Kind",
    XmlDocumentation = "Какая иконка показана.",
    PropertyXmlDocumentation = "Какая иконка показана.")]
public sealed partial class PackIcon : Control
{
    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateTemplate();
    }

    private static void OnKindChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
    {
        if (target is PackIcon icon)
            icon.UpdateTemplate();
    }

    private void UpdateTemplate()
    {
        if (GetTemplateChild("PART_Icon") is not ContentControl host)
            return;

        host.Template = TryFindResource("Icon." + Kind) as ControlTemplate
            ?? TryFindResource("Icon.Fallback") as ControlTemplate;
    }
}
