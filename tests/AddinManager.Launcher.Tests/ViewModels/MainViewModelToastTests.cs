using System.IO;
using AddinManager.Localization;
using AddinManager.Launcher.Services;
using AddinManager.Theming;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>
/// Тост-подтверждение смены темы/языка (<see cref="MainViewModel.ToastMessage"/>/
/// <see cref="MainViewModel.IsToastVisible"/>): текст — тот же, что в тултипе кнопки, культуру
/// выставляет сам тест. Автоскрытие по таймеру не тестируем (время), только появление и смену.
/// </summary>
public sealed class MainViewModelToastTests
{
    [Fact]
    public void Initial_NoToast()
    {
        var model = NewModel();

        Assert.False(model.IsToastVisible);
        Assert.Null(model.ToastMessage);
    }

    [Fact]
    public void CycleTheme_UpdatesModeTooltipAndSchemePreviews()
    {
        TestCulture.RunIn("en", () =>
        {
            var model = NewModel();
            ColorSchemeOptionViewModel option = model.ColorSchemeOptions.Single(item => item.Id == "natural");
            string lightPreview = option.PreviewBackground;
            Assert.Equal(AppTheme.System, model.ThemeMode);

            model.CycleThemeCommand.Execute(null);

            Assert.Equal(AppTheme.Light, model.ThemeMode);
            Assert.Equal("Theme: Light", model.ToastMessage);

            model.ThemeMode = AppTheme.Dark;

            Assert.Equal("Theme: Dark", model.ThemeButtonTooltip);
            Assert.Equal(ColorSchemeCatalog.GetOrDefault("natural").Dark.PreviewBackground, option.PreviewBackground);
            Assert.NotEqual(lightPreview, option.PreviewBackground);
        });
    }

    [Fact]
    public void SelectColorScheme_UpdatesCurrentAndShowsToast()
    {
        TestCulture.RunIn("en", () =>
        {
            var model = NewModel();
            Assert.Equal("natural", model.CurrentColorSchemeId);

            ColorSchemeOptionViewModel option =
                model.ColorSchemeOptions.Single(item => item.Id == "catppuccin-frappe");
            model.SelectColorSchemeCommand.Execute(option);

            Assert.Equal("catppuccin-frappe", model.CurrentColorSchemeId);
            Assert.True(option.IsSelected);
            Assert.True(model.IsToastVisible);
            Assert.Equal("Color scheme: Catppuccin Frappe", model.ToastMessage);
            Assert.False(model.IsColorSchemePickerOpen);
        });
    }

    [Fact]
    public void ColorSchemeSearch_FiltersTheAvailableList()
    {
        TestCulture.RunIn("en", () =>
        {
            var model = NewModel();

            model.ToggleColorSchemePickerCommand.Execute(null);
            model.ColorSchemeSearchText = "catppuccin";

            Assert.True(model.IsColorSchemePickerOpen);
            Assert.Equal(3, model.FilteredColorSchemes.Count);
            Assert.All(
                model.FilteredColorSchemes,
                option => Assert.Contains("Catppuccin", option.Name, StringComparison.Ordinal));
        });
    }

    [Fact]
    public void ColorSchemeNames_AreLocalized()
    {
        TestCulture.RunIn("ru", () =>
        {
            var model = NewModel();

            Assert.Equal("Естественная", model.ColorSchemeOptions.Single(option => option.Id == "natural").Name);
            Assert.Equal("Цветовая схема: Естественная", model.ColorSchemeButtonTooltip);
        });
    }

    [Fact]
    public void FontSettings_ListsInstalledFontsAndSelectsThem()
    {
        TestCulture.RunIn("en", () =>
        {
            var model = NewModel();

            model.ToggleFontSettingsCommand.Execute(null);
            Assert.True(model.IsFontSettingsOpen);
            Assert.NotEmpty(model.FilteredFonts);

            model.FontSearchText = model.InterfaceFont;
            FontOptionViewModel interfaceFont = Assert.Single(
                model.FilteredFonts, option => option.IsSelected);
            Assert.Equal(model.InterfaceFont, interfaceFont.Name);

            model.SelectFontCommand.Execute(interfaceFont);
            Assert.Equal(interfaceFont.Name, model.InterfaceFont);
            Assert.False(model.IsFontSettingsOpen);

            model.IsCodeFontTarget = true;
            Assert.True(model.IsCodeFontTarget);
            Assert.False(model.IsInterfaceFontTarget);
            Assert.Contains(model.FilteredFonts, option => option.Name == model.CodeFont && option.IsSelected);
        });
    }

    [Fact]
    public void CycleLanguage_ShowsToastWithNewLanguageName()
    {
        TestCulture.RunIn("ru", () =>
        {
            var model = NewModel();
            Assert.Equal(AppLanguage.System, model.AppLanguage);

            model.CycleLanguageCommand.Execute(null);

            Assert.True(model.IsToastVisible);
            Assert.Equal("Язык: Русский", model.ToastMessage);
        });
    }

    [Fact]
    public void ToastRequested_ShowsToast()
    {
        var toast = new FakeToastService();
        var model = NewModel(toast);

        toast.RaiseToastRequested("hello");

        Assert.True(model.IsToastVisible);
        Assert.Equal("hello", model.ToastMessage);
    }

    [Fact]
    public void Dispose_UnsubscribesFromServices()
    {
        var toast = new FakeToastService();
        var localization = new FakeLocalizationService();
        var guard = new FakeRevitProcessGuard();
        var model = NewModel(toast, localization, guard);

        model.Dispose();
        toast.RaiseToastRequested("after dispose");
        localization.RaiseLanguageChanged();
        guard.RaiseChanged();
        model.Dispose();

        Assert.False(model.IsToastVisible);
    }

    private static MainViewModel NewModel() => NewModel(new FakeToastService());

    private static MainViewModel NewModel(
        FakeToastService toast,
        FakeLocalizationService? localization = null,
        FakeRevitProcessGuard? guard = null) => new(
        new ColorSchemeService(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "color-scheme.txt")),
        new ThemeService(static () => false, Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "theme.txt")),
        new AddinManager.Fonts.FontSettingsService(string.Empty),
        localization ?? new FakeLocalizationService(),
        new FakeAppScaleService(),
        TestLocalization.For<MainViewModel>(),
        new RecordingUiDispatcher(),
        guard ?? new FakeRevitProcessGuard(),
        toast,
        new FakeDialogService(),
        new UpdateService(new FakeUpdateChecker(), Microsoft.Extensions.Logging.Abstractions.NullLogger<UpdateService>.Instance),
        new FakeUrlOpener());
}
