using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using AddinManager.Theming;

namespace AddinManager.Theming.Wpf;

/// <summary>Applies a color scheme palette to the application resources.</summary>
public static class ColorSchemeDictionaries
{
    private static ResourceDictionary? _applied;

    /// <summary>Replaces the active color scheme dictionary with the given palette.</summary>
    /// <param name="palette">The resolved palette to apply.</param>
    public static void Apply(ColorSchemePalette palette)
    {
        var app = Application.Current;
        var dictionaries = app.Resources.MergedDictionaries;
        if (_applied is not null)
            dictionaries.Remove(_applied);

        var dictionary = CreateDictionary(palette);
        dictionaries.Add(dictionary);
        _applied = dictionary;
    }

    private static ResourceDictionary CreateDictionary(ColorSchemePalette palette)
    {
        var dictionary = new ResourceDictionary();
        AddBrush(dictionary, "AppBackgroundBrush", palette.AppBackground);
        AddBrush(dictionary, "AppForegroundBrush", palette.AppForeground);
        AddBrush(dictionary, "AppBorderBrush", palette.AppBorder);
        AddBrush(dictionary, "DialogSurfaceBrush", palette.DialogSurface);
        AddBrush(dictionary, "DialogBorderBrush", palette.DialogBorder);
        AddBrush(dictionary, "EditorAccentBrush", palette.EditorAccent);
        AddBrush(dictionary, "CaptionHoverBrush", palette.CaptionHover);
        AddBrush(dictionary, "CaptionCloseHoverBrush", palette.CaptionCloseHover);
        AddBrush(dictionary, "SectionSurfaceBrush", palette.SectionSurface);
        AddBrush(dictionary, "SectionBorderBrush", palette.SectionBorder);
        AddBrush(dictionary, "NestedCardBrush", palette.NestedCard);
        AddBrush(dictionary, "NestedCardBorderBrush", palette.NestedCardBorder);
        AddBrush(dictionary, "NestedRowBrush", palette.NestedRow);
        AddBrush(dictionary, "NestedRowBorderBrush", palette.NestedRowBorder);
        AddBrush(dictionary, "ChipSurfaceBrush", palette.ChipSurface);
        AddBrush(dictionary, "ChipBorderBrush", palette.ChipBorder);
        AddBrush(dictionary, "ChipActiveSurfaceBrush", palette.ChipActiveSurface);
        AddBrush(dictionary, "ChipActiveBorderBrush", palette.ChipActiveBorder);
        AddBrush(dictionary, "TooltipLabelBrush", palette.TooltipLabel);
        AddBrush(dictionary, "WarningBackgroundBrush", palette.WarningBackground);
        AddBrush(dictionary, "WarningBorderBrush", palette.WarningBorder);
        AddBrush(dictionary, "WarningTitleBrush", palette.WarningTitle);
        AddBrush(dictionary, "ErrorBrush", palette.Error);
        AddBrush(dictionary, "WarningIconBrush", palette.WarningIcon);
        AddBrush(dictionary, "MarkupTagBrush", palette.MarkupTag);
        AddBrush(dictionary, "MarkupAttributeNameBrush", palette.MarkupAttributeName);
        AddBrush(dictionary, "MarkupAttributeValueBrush", palette.MarkupAttributeValue);
        AddBrush(dictionary, "MarkupMetaBrush", palette.MarkupMeta);
        dictionary["DialogShadowEffect"] = new DropShadowEffect
        {
            BlurRadius = 24,
            Color = ParseColor(palette.DialogShadowColor),
            Direction = 270,
            Opacity = palette.DialogShadowOpacity,
            ShadowDepth = 6,
        };
        return dictionary;
    }

    private static void AddBrush(ResourceDictionary dictionary, string key, string hex)
    {
        var brush = new SolidColorBrush(ParseColor(hex));
        brush.Freeze();
        dictionary[key] = brush;
    }

    private static Color ParseColor(string hex) => (Color)ColorConverter.ConvertFromString(hex);
}
