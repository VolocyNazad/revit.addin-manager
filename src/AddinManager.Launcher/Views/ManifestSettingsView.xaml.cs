using AddinManager.Launcher.Composition;

namespace AddinManager.Launcher.Views;

/// <summary>Вид файловой подпанели ManifestSettings — DataContext ставит <see cref="ServiceCollectionExtensions.AddModule{TView}"/>.</summary>
public partial class ManifestSettingsView
{
    /// <summary>Создает вид.</summary>
    public ManifestSettingsView() => InitializeComponent();
}
