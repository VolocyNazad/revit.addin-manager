using System.IO;
using System.Windows.Media;
using Xunit;

namespace AddinManager.Theming.Wpf.Tests;

/// <summary>Validates the built-in color scheme catalog and its palette tokens.</summary>
public sealed class ColorSchemeCatalogTests
{
    [Fact]
    public void Catalog_HasUniqueIdentifiersAndDisplayNames()
    {
        Assert.NotEmpty(ColorSchemeCatalog.All);
        Assert.Equal(
            ColorSchemeCatalog.All.Count,
            ColorSchemeCatalog.All.Select(scheme => scheme.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(
            ColorSchemeCatalog.All.Count,
            ColorSchemeCatalog.All.Select(scheme => scheme.DisplayName).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Contains(ColorSchemeCatalog.All, scheme => scheme.Id == ColorSchemeCatalog.DefaultId);
    }

    [Fact]
    public void EveryPaletteToken_IsAValidColor()
    {
        foreach (ColorSchemeDefinition scheme in ColorSchemeCatalog.All)
        {
            var palettes = new List<ColorSchemePalette> { scheme.Light };
            if (scheme.Dark is not null)
                palettes.Add(scheme.Dark);

            foreach (ColorSchemePalette palette in palettes)
            {
                foreach (string color in PaletteColors(palette))
                    Assert.IsType<Color>(ColorConverter.ConvertFromString(color));
            }
        }
    }

    [Fact]
    public void EverySchemeHasLightAndDarkPalettes()
    {
        foreach (ColorSchemeDefinition scheme in ColorSchemeCatalog.All)
        {
            Assert.False(scheme.Light.IsDark);
            Assert.True(scheme.Dark.IsDark);
            Assert.Same(scheme.Light, scheme.Resolve(dark: false));
            Assert.Same(scheme.Dark, scheme.Resolve(dark: true));
        }
    }

    [Fact]
    public void LegacyAndUnknownIdentifiers_ResolveToCatalogSchemes()
    {
        Assert.Equal("natural", ColorSchemeCatalog.GetOrDefault("System").Id);
        Assert.Equal("natural", ColorSchemeCatalog.GetOrDefault("Light").Id);
        Assert.Equal("natural", ColorSchemeCatalog.GetOrDefault("Dark").Id);
        Assert.Equal("natural", ColorSchemeCatalog.GetOrDefault("opencode").Id);
        Assert.Equal("natural", ColorSchemeCatalog.GetOrDefault("missing").Id);
    }

    private static IEnumerable<string> PaletteColors(ColorSchemePalette palette) =>
    [
        palette.AppBackground,
        palette.AppForeground,
        palette.AppBorder,
        palette.DialogSurface,
        palette.DialogBorder,
        palette.DialogShadowColor,
        palette.EditorAccent,
        palette.CaptionHover,
        palette.CaptionCloseHover,
        palette.SectionSurface,
        palette.SectionBorder,
        palette.NestedCard,
        palette.NestedCardBorder,
        palette.NestedRow,
        palette.NestedRowBorder,
        palette.ChipSurface,
        palette.ChipBorder,
        palette.ChipActiveSurface,
        palette.ChipActiveBorder,
        palette.TooltipLabel,
        palette.WarningBackground,
        palette.WarningBorder,
        palette.WarningTitle,
        palette.Accent,
        palette.Error,
        palette.WarningIcon,
        palette.MarkupTag,
        palette.MarkupAttributeName,
        palette.MarkupAttributeValue,
        palette.MarkupMeta,
    ];
}
