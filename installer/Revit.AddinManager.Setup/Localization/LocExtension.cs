using System.Windows.Markup;

namespace Revit.AddinManager.Setup.Localization;

/// <summary>Расширение разметки XAML, возвращающее локализованную строку установщика.</summary>
[MarkupExtensionReturnType(typeof(string))]
public sealed class LocExtension : MarkupExtension
{
    /// <summary>Создаёт экземпляр расширения.</summary>
    public LocExtension()
    {
    }

    /// <summary>Создаёт экземпляр расширения с ключом ресурса.</summary>
    /// <param name="key">Ключ ресурса.</param>
    public LocExtension(string key)
    {
        Key = key;
    }

    /// <summary>Получает или задаёт ключ ресурса.</summary>
    public string Key { get; set; } = string.Empty;

    /// <inheritdoc />
    public override object ProvideValue(IServiceProvider serviceProvider) =>
        SetupStrings.Get(Key);
}
