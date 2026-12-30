using System.Windows.Markup;

namespace Revit.AddinManager.Setup.Localization;

/// <summary>XAML markup extension that returns a localized setup string.</summary>
[MarkupExtensionReturnType(typeof(string))]
public sealed class LocExtension : MarkupExtension
{
    /// <summary>Creates an instance of the extension.</summary>
    public LocExtension()
    {
    }

    /// <summary>Creates an instance of the extension with a resource key.</summary>
    /// <param name="key">The resource key.</param>
    public LocExtension(string key)
    {
        Key = key;
    }

    /// <summary>Gets or sets the resource key.</summary>
    public string Key { get; set; } = string.Empty;

    /// <inheritdoc />
    public override object ProvideValue(IServiceProvider serviceProvider) =>
        SetupStrings.Get(Key);
}
