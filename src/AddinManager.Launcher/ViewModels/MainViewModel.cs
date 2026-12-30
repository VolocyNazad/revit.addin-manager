using System.Collections.ObjectModel;
using AddinManager.Core.Abstractions;
using AddinManager.Core.Abstractions.Guard;
using AddinManager.Fonts.Abstractions;
using AddinManager.Fonts.Wpf;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.Services;
using AddinManager.Localization;
using AddinManager.Localization.Abstractions;
using AddinManager.Scaling;
using AddinManager.Scaling.Abstractions;
using AddinManager.Theming;
using AddinManager.Theming.Abstractions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Localization;

namespace AddinManager.Launcher.ViewModels;

/// <summary>
/// Состояние главного окна: раскладка, тема, язык и масштаб. Зонные ViewModel (Toolbar/List/Editor/...) в композицию
/// главного окна не входят — каждый вид получает свою ViewModel напрямую через DependencyInjection/ViewModelLocator.
/// </summary>
public sealed partial class MainViewModel : ObservableObject, IDisposable
{
    /// <summary>Сколько висит тост-подтверждение смены темы/языка/масштаба.</summary>
    private static readonly TimeSpan ToastLifetime = TimeSpan.FromSeconds(2.5);

    private readonly IColorSchemeService _colorSchemeService;
    private readonly IThemeService _themeService;
    private readonly IFontSettingsService _fontSettingsService;
    private readonly ILocalizationService _localizationService;
    private readonly IAppScaleService _appScaleService;
    private readonly IStringLocalizer<MainViewModel> _localizer;
    private readonly IUiDispatcher _dispatcher;
    private readonly IRevitProcessGuard _guard;
    private readonly IDialogService _dialogService;
    private readonly IUpdateService _updateService;
    private readonly IToastService _toastService;
    private readonly IUrlOpener _urlOpener;
    private readonly IUpdateDownloader? _updateDownloader;
    private readonly IUpdateLauncher? _updateLauncher;
    private readonly IApplicationLifetime? _applicationLifetime;
    private readonly IWindowSettings? _windowSettings;
    private readonly CancellationTokenSource _lifetimeCancellation = new();
    private CancellationTokenSource? _toastLifetime;
    private IReadOnlyList<string>? _availableFonts;
    private bool _isInterfaceFontTarget = true;
    private int _toastGeneration;
    private bool _disposed;

    [ObservableProperty]
    private MainLayout _mainLayout;

    [ObservableProperty]
    private double _listFraction;

    [ObservableProperty]
    private string? _toastMessage;

    [ObservableProperty]
    private bool _isToastVisible;

    /// <summary>Revit запущен прямо сейчас (по последнему опросу сторожа).</summary>
    [ObservableProperty]
    private bool _isRevitRunning;

    /// <summary>Предупреждение о запущенном Revit скрыто крестиком до его закрытия.</summary>
    [ObservableProperty]
    private bool _isRevitWarningDismissed;

    /// <summary>Возвращает или задаёт текст поиска по цветовым схемам.</summary>
    [ObservableProperty]
    private string _colorSchemeSearchText = string.Empty;

    /// <summary>Возвращает или задаёт, открыт ли выбор цветовой схемы.</summary>
    [ObservableProperty]
    private bool _isColorSchemePickerOpen;

    /// <summary>Возвращает или задаёт, открыто ли всплывающее окно настроек шрифтов.</summary>
    [ObservableProperty]
    private bool _isFontSettingsOpen;

    /// <summary>Возвращает или задаёт текст поиска по шрифтам.</summary>
    [ObservableProperty]
    private string _fontSearchText = string.Empty;

    /// <summary>Создает модель.</summary>
    /// <param name="colorSchemeService">Сервис цветовой схемы.</param>
    /// <param name="themeService">Сервис темы.</param>
    /// <param name="fontSettingsService">Сервис шрифтов.</param>
    /// <param name="localizationService">Сервис языка.</param>
    /// <param name="appScaleService">Сервис масштаба интерфейса.</param>
    /// <param name="localizer">Строки шапки окна.</param>
    /// <param name="dispatcher">Маршалинг гашения тоста и событий сторожа в поток UI.</param>
    /// <param name="guard">Сторож запущенного Revit — баннер сам появляется/исчезает.</param>
    /// <param name="toastService">Шина тостов — чужие просьбы показываем как свои.</param>
    /// <param name="dialogService">Диалог "доступно обновление".</param>
    /// <param name="updateService">Проверка новой версии.</param>
    /// <param name="urlOpener">Открытие ссылок поддержки/скачивания в браузере.</param>
    /// <param name="updateDownloader">Загрузка и проверка подписи Setup.exe для обновления из приложения.</param>
    /// <param name="updateLauncher">Тихий запуск скачанного Setup.exe.</param>
    /// <param name="applicationLifetime">Завершение лаунчера перед заменой файлов установщиком.</param>
    /// <param name="windowSettings">Сохраняет раскладку, режим редактора и границы окна.</param>
    public MainViewModel(
        IColorSchemeService colorSchemeService,
        IThemeService themeService,
        IFontSettingsService fontSettingsService,
        ILocalizationService localizationService,
        IAppScaleService appScaleService,
        IStringLocalizer<MainViewModel> localizer,
        IUiDispatcher dispatcher,
        IRevitProcessGuard guard,
        IToastService toastService,
        IDialogService dialogService,
        IUpdateService updateService,
        IUrlOpener urlOpener,
        IUpdateDownloader? updateDownloader = null,
        IUpdateLauncher? updateLauncher = null,
        IApplicationLifetime? applicationLifetime = null,
        IWindowSettings? windowSettings = null)
    {
        _windowSettings = windowSettings;
        _mainLayout = _windowSettings?.MainLayout ?? MainLayout.Split;
        _listFraction = _windowSettings?.ListFraction ?? 0.30;
        _colorSchemeService = colorSchemeService;
        _themeService = themeService;
        _fontSettingsService = fontSettingsService;
        _localizer = localizer;
        ColorSchemeOptions =
        [
            .. ColorSchemeCatalog.All.Select(scheme =>
            {
                ColorSchemePalette palette = scheme.Resolve(themeService.IsDark);
                return new ColorSchemeOptionViewModel(
                    scheme.Id,
                    ColorSchemeDisplayName(scheme.Id),
                    palette.PreviewBackground,
                    palette.PreviewAccent,
                    string.Equals(scheme.Id, colorSchemeService.CurrentId, StringComparison.OrdinalIgnoreCase));
            }),
        ];
        RefreshColorSchemeFilter();
        RefreshFontFilter();
        _localizationService = localizationService;
        _appScaleService = appScaleService;
        _dispatcher = dispatcher;
        _guard = guard;
        _dialogService = dialogService;
        _updateService = updateService;
        _toastService = toastService;
        _urlOpener = urlOpener;
        _updateDownloader = updateDownloader;
        _updateLauncher = updateLauncher;
        _applicationLifetime = applicationLifetime;
        _localizationService.LanguageChanged += OnLanguageChanged;
        // Событие сторожа может прийти не из потока UI (таймер опроса) — маршалим так же,
        // как ListViewModel маршалит FileSystemWatcher.
        _guard.Changed += OnGuardChanged;
        _guard.Start();
        SyncRevitState();
        _toastService.ToastRequested += OnToastRequested;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _lifetimeCancellation.Cancel();
        _toastLifetime?.Cancel();
        _toastLifetime?.Dispose();
        _toastLifetime = null;
        _localizationService.LanguageChanged -= OnLanguageChanged;
        _guard.Changed -= OnGuardChanged;
        _toastService.ToastRequested -= OnToastRequested;
        _lifetimeCancellation.Dispose();
    }

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        RefreshColorSchemeNames();
        RefreshColorSchemeFilter();
        RefreshSnapshot();
    }

    private void OnGuardChanged(object? sender, EventArgs e) => _dispatcher.Invoke(SyncRevitState);

    private void OnToastRequested(object? sender, ToastRequestedEventArgs e) => ShowToast(e.Message);

    /// <summary>Переключить раскладку главных зон.</summary>
    [RelayCommand]
    public void SetMainLayout(MainLayout layout) => MainLayout = layout;

    /// <summary>Возвращает все доступные цветовые схемы.</summary>
    public IReadOnlyList<ColorSchemeOptionViewModel> ColorSchemeOptions { get; }

    /// <summary>Возвращает цветовые схемы, подходящие под текущий текст поиска.</summary>
    public ObservableCollection<ColorSchemeOptionViewModel> FilteredColorSchemes { get; } = [];

    /// <summary>Возвращает или задаёт выбранный режим темы.</summary>
    public AppTheme ThemeMode
    {
        get => _themeService.Theme;
        set
        {
            _themeService.SetTheme(value);
            RefreshColorSchemePreviews();
            OnPropertyChanged();
            OnPropertyChanged(nameof(ThemeButtonTooltip));
        }
    }

    /// <summary>Циклически переключает режим темы: системный, светлый, тёмный.</summary>
    [RelayCommand]
    public void CycleTheme()
    {
        ThemeMode = ThemeMode switch
        {
            AppTheme.System => AppTheme.Light,
            AppTheme.Light => AppTheme.Dark,
            _ => AppTheme.System,
        };
        ShowToast(ThemeButtonTooltip);
    }

    /// <summary>Обновляет образцы предпросмотра схем для текущего светлого или тёмного режима.</summary>
    public void RefreshColorSchemePreviews()
    {
        foreach (ColorSchemeOptionViewModel option in ColorSchemeOptions)
        {
            ColorSchemePalette palette = ColorSchemeCatalog.GetOrDefault(option.Id).Resolve(_themeService.IsDark);
            option.PreviewBackground = palette.PreviewBackground;
            option.PreviewAccent = palette.PreviewAccent;
        }
    }

    /// <summary>Возвращает идентификатор выбранной цветовой схемы.</summary>
    public string CurrentColorSchemeId => _colorSchemeService.CurrentId;

    /// <summary>Возвращает установленные шрифты, подходящие под текст поиска для активной цели шрифта.</summary>
    public ObservableCollection<FontOptionViewModel> FilteredFonts { get; } = [];

    /// <summary>Возвращает или задаёт, активен ли список шрифтов интерфейса.</summary>
    public bool IsInterfaceFontTarget
    {
        get => _isInterfaceFontTarget;
        set
        {
            if (_isInterfaceFontTarget == value) return;
            _isInterfaceFontTarget = value;
            FontSearchText = string.Empty;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsCodeFontTarget));
            RefreshFontFilter();
        }
    }

    /// <summary>Возвращает или задаёт, активен ли список шрифтов кода.</summary>
    public bool IsCodeFontTarget
    {
        get => !_isInterfaceFontTarget;
        set
        {
            if (!value || !_isInterfaceFontTarget) return;
            _isInterfaceFontTarget = false;
            FontSearchText = string.Empty;
            OnPropertyChanged(nameof(IsInterfaceFontTarget));
            OnPropertyChanged();
            RefreshFontFilter();
        }
    }

    /// <summary>Возвращает или задаёт имя семейства шрифтов интерфейса.</summary>
    public string InterfaceFont
    {
        get => _fontSettingsService.InterfaceFont;
        set
        {
            _fontSettingsService.SetInterfaceFont(value ?? string.Empty);
            OnPropertyChanged();
        }
    }

    /// <summary>Возвращает или задаёт имя семейства шрифтов кода.</summary>
    public string CodeFont
    {
        get => _fontSettingsService.CodeFont;
        set
        {
            _fontSettingsService.SetCodeFont(value ?? string.Empty);
            OnPropertyChanged();
        }
    }

    /// <summary>Переключает всплывающее окно выбора цветовой схемы.</summary>
    [RelayCommand]
    public void ToggleColorSchemePicker()
    {
        IsColorSchemePickerOpen = !IsColorSchemePickerOpen;
        if (IsColorSchemePickerOpen)
            RefreshColorSchemeFilter();
    }

    /// <summary>Выбирает цветовую схему и закрывает окно выбора.</summary>
    /// <param name="option">Выбранная строка схемы.</param>
    [RelayCommand]
    public void SelectColorScheme(ColorSchemeOptionViewModel? option)
    {
        if (option is null) return;
        _colorSchemeService.SetScheme(option.Id);
        foreach (ColorSchemeOptionViewModel item in ColorSchemeOptions)
            item.IsSelected = string.Equals(item.Id, option.Id, StringComparison.OrdinalIgnoreCase);
        OnPropertyChanged(nameof(CurrentColorSchemeId));
        OnPropertyChanged(nameof(ColorSchemeButtonTooltip));
        IsColorSchemePickerOpen = false;
        ShowToast(ColorSchemeButtonTooltip);
    }

    /// <summary>Переключает всплывающее окно настроек шрифтов.</summary>
    [RelayCommand]
    public void ToggleFontSettings()
    {
        IsFontSettingsOpen = !IsFontSettingsOpen;
        if (IsFontSettingsOpen)
            RefreshFontFilter();
    }

    /// <summary>Выбирает установленный шрифт для активной цели шрифта.</summary>
    /// <param name="option">Выбранная строка шрифта.</param>
    [RelayCommand]
    public void SelectFont(FontOptionViewModel? option)
    {
        if (option is null) return;
        if (IsInterfaceFontTarget)
            InterfaceFont = option.Name;
        else
            CodeFont = option.Name;
        RefreshFontFilter();
        IsFontSettingsOpen = false;
        ShowToast(string.Format(_localizer["FontChangedToast"], option.Name));
    }

    /// <summary>Выбранный язык интерфейса.</summary>
    public AppLanguage AppLanguage
    {
        get => _localizationService.Language;
        set
        {
            _localizationService.SetLanguage(value);
            RefreshSnapshot();
        }
    }

    /// <summary>Круговая смена языка: система, русский, английский.</summary>
    [RelayCommand]
    public void CycleLanguage()
    {
        AppLanguage = AppLanguage switch
        {
            AppLanguage.System => AppLanguage.Russian,
            AppLanguage.Russian => AppLanguage.English,
            _ => AppLanguage.System,
        };
        ShowToast(LanguageButtonTooltip);
    }

    /// <summary>Выбранный масштаб интерфейса в процентах.</summary>
    public int AppScalePercent
    {
        get => _appScaleService.ScalePercent;
        set
        {
            _appScaleService.SetScalePercent(value);
            RefreshSnapshot();
        }
    }

    /// <summary>Подпись кнопки масштаба: текущее значение, например <c>100%</c>.</summary>
    public string ScaleButtonLabel => $"{AppScalePercent}%";

    /// <summary>Пресеты масштаба для меню кнопки: от 75 до 125 % с шагом 5 %.</summary>
    public IReadOnlyList<ScaleOptionViewModel> ScaleOptions { get; } =
    [
        new(75),
        new(80),
        new(85),
        new(90),
        new(95),
        new(100),
        new(105),
        new(110),
        new(115),
        new(120),
        new(125),
    ];

    /// <summary>Шаг изменения масштаба для колеса мыши и меню — 5 %.</summary>
    public const int ScaleStepPercent = 5;

    /// <summary>Выбрать масштаб интерфейса и показать подтверждение.</summary>
    /// <param name="percent">Новый масштаб в процентах.</param>
    [RelayCommand]
    public void SetScale(int percent)
    {
        AppScalePercent = percent;
        ShowToast(ScaleButtonTooltip);
    }

    /// <summary>Изменить масштаб на шаг по направлению из колеса мыши.</summary>
    /// <param name="direction">Направление шага: положительное — увеличить, отрицательное — уменьшить.</param>
    [RelayCommand]
    private void StepScaleBy(int direction) => StepScale(direction);

    /// <summary>Изменить масштаб на один шаг вверх или вниз с ограничением диапазона.</summary>
    /// <param name="direction">Направление: положительное — увеличить, отрицательное — уменьшить.</param>
    /// <returns><see langword="true"/>, если масштаб изменился; на границе диапазона — <see langword="false"/>.</returns>
    public bool StepScale(int direction)
    {
        if (direction == 0)
            return false;

        int next = Math.Clamp(
            AppScalePercent + Math.Sign(direction) * ScaleStepPercent,
            AppScaleService.MinimumPercent,
            AppScaleService.MaximumPercent);
        if (next == AppScalePercent)
            return false;

        SetScale(next);
        return true;
    }

    /// <summary>Тултип кнопки раскладки "только список" (хоткей: Ctrl+1).</summary>
    public string ListOnlyTooltip => $"{_localizer["Layout_ListOnlyTooltip"]} (Ctrl+1)";

    /// <summary>Тултип кнопки раскладки "список и редактор" (хоткей: Ctrl+2).</summary>
    public string SplitTooltip => $"{_localizer["Layout_SplitTooltip"]} (Ctrl+2)";

    /// <summary>Тултип кнопки раскладки "только редактор" (хоткей: Ctrl+3).</summary>
    public string EditorOnlyTooltip => $"{_localizer["Layout_EditorOnlyTooltip"]} (Ctrl+3)";

    /// <summary>Тултип кнопки цветовой схемы ("Цветовая схема: ...").</summary>
    public string ColorSchemeButtonTooltip =>
        string.Format(_localizer["ColorSchemeButtonTooltip"], ColorSchemeDisplayName(_colorSchemeService.CurrentId));

    /// <summary>Возвращает тултип кнопки режима темы.</summary>
    public string ThemeButtonTooltip =>
        string.Format(_localizer["ThemeButtonTooltip"], ThemeDisplayName(ThemeMode));

    /// <summary>Возвращает тултип кнопки настроек шрифтов.</summary>
    public string FontSettingsTooltip => _localizer["FontSettingsTooltip"];

    /// <summary>Возвращает плейсхолдер поиска по цветовым схемам.</summary>
    public string ColorSchemeSearchPlaceholder => _localizer["ColorSchemeSearchPlaceholder"];

    /// <summary>Возвращает плейсхолдер поиска по шрифтам.</summary>
    public string FontSearchPlaceholder => _localizer["FontSearchPlaceholder"];

    /// <summary>Возвращает подпись шрифта интерфейса.</summary>
    public string InterfaceFontLabel => _localizer["InterfaceFontLabel"];

    /// <summary>Возвращает описание шрифта интерфейса.</summary>
    public string InterfaceFontDescription => _localizer["InterfaceFontDescription"];

    /// <summary>Возвращает подпись шрифта кода.</summary>
    public string CodeFontLabel => _localizer["CodeFontLabel"];

    /// <summary>Возвращает описание шрифта кода.</summary>
    public string CodeFontDescription => _localizer["CodeFontDescription"];

    /// <summary>Тултип кнопки языка ("Язык: ...").</summary>
    public string LanguageButtonTooltip =>
        string.Format(_localizer["LanguageButtonTooltip"], LanguageDisplayName(AppLanguage));

    /// <summary>Тултип кнопки масштаба ("Масштаб: ...").</summary>
    public string ScaleButtonTooltip =>
        string.Format(_localizer["ScaleButtonTooltip"], AppScalePercent);

    /// <summary>Тултип кнопки проверки обновлений (хоткей: Ctrl+U).</summary>
    public string UpdateButtonTooltip => $"{_localizer["UpdateButtonTooltip"]} (Ctrl+U)";

    /// <summary>Тултип кнопки поддержки.</summary>
    public string SupportButtonTooltip => _localizer["SupportButtonTooltip"];

    /// <summary>Тултип кнопки спонсорства.</summary>
    public string SponsorButtonTooltip => _localizer["SponsorButtonTooltip"];

    private string LanguageDisplayName(AppLanguage language) => _localizer[$"LanguageName_{language}"];

    private string ThemeDisplayName(AppTheme theme) => _localizer[$"ThemeName_{theme}"];

    private string ColorSchemeDisplayName(string id) =>
        _localizer[$"ColorSchemeName_{id.Replace('-', '_')}"];

    private void RefreshColorSchemeNames()
    {
        foreach (ColorSchemeOptionViewModel option in ColorSchemeOptions)
            option.Name = ColorSchemeDisplayName(option.Id);
    }

    private void RefreshColorSchemeFilter()
    {
        string query = ColorSchemeSearchText.Trim();
        FilteredColorSchemes.Clear();
        foreach (ColorSchemeOptionViewModel option in ColorSchemeOptions)
        {
            if (query.Length == 0
                || option.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || option.Id.Contains(query, StringComparison.OrdinalIgnoreCase))
                FilteredColorSchemes.Add(option);
        }
    }

    private void RefreshFontFilter()
    {
        string query = FontSearchText.Trim();
        string current = IsInterfaceFontTarget ? InterfaceFont : CodeFont;
        IEnumerable<string> names = _availableFonts ??= FontCatalog.InstalledFontNames;
        if (!names.Contains(current, StringComparer.OrdinalIgnoreCase))
            names = names.Prepend(current);

        FilteredFonts.Clear();
        foreach (string name in names)
        {
            if (query.Length == 0 || name.Contains(query, StringComparison.OrdinalIgnoreCase))
                FilteredFonts.Add(new FontOptionViewModel(
                    name,
                    string.Equals(name, current, StringComparison.OrdinalIgnoreCase)));
        }
    }

    /// <summary>
    /// Показывает тост и гасит через <see cref="ToastLifetime"/>: повторный показ отменяет
    /// предыдущий таймер, поколение страхует от гашения нового тоста старым.
    /// </summary>
    private void ShowToast(string message)
    {
        if (_disposed) return;
        _toastLifetime?.Cancel();
        _toastLifetime?.Dispose();
        ToastMessage = message;
        IsToastVisible = true;

        var lifetime = _toastLifetime = new CancellationTokenSource();
        var generation = ++_toastGeneration;
        _ = HideToastAfterDelayAsync(lifetime.Token, generation);
    }

    private async Task HideToastAfterDelayAsync(CancellationToken token, int generation)
    {
        try
        {
            await Task.Delay(ToastLifetime, token);
        }
        catch (TaskCanceledException)
        {
            return;
        }

        if (!_disposed && generation == _toastGeneration)
            _dispatcher.Invoke(() => IsToastVisible = false);
    }

    /// <summary>Текст висящего предупреждения о запущенном Revit, со списком версий.</summary>
    public string RevitWarningText =>
        string.Format(_localizer["RevitRunningWarning"], string.Join(", ", _guard.RunningVersions.OrderBy(version => version, StringComparer.Ordinal)));

    /// <summary>Тултип крестика предупреждения.</summary>
    public string DismissRevitWarningTooltip => _localizer["RevitWarning_DismissTooltip"];

    /// <summary>Показывать предупреждение: Revit запущен и его не скрывали крестиком.</summary>
    public bool ShowRevitWarning => IsRevitRunning && !IsRevitWarningDismissed;

    /// <summary>Скрыть предупреждение до закрытия Revit (следующий запуск покажет снова).</summary>
    [RelayCommand]
    public void DismissRevitWarning() => IsRevitWarningDismissed = true;

    /// <summary>Внеочередной опрос сторожа (фокус окна).</summary>
    public void RefreshRevitGuard() => _guard.CheckNow();

    /// <summary>
    /// Проверяет новую версию: есть обновление — диалог с предложением скачать, нет — тост
    /// "актуально", ошибка сети/GitHub — тост с причиной.
    /// </summary>
    [RelayCommand]
    private async Task CheckForUpdatesAsync()
    {
        if (_disposed) return;
        try
        {
            UpdateOutcome outcome = await _updateService.CheckAsync(manualCheck: true, _lifetimeCancellation.Token);
            if (_disposed) return;
            await ShowManualUpdateOutcomeAsync(outcome);
        }
        catch (OperationCanceledException) when (_disposed)
        {
            // The launcher is closing.
        }
    }

    private async Task ShowManualUpdateOutcomeAsync(UpdateOutcome outcome)
    {
        switch (outcome.Kind)
        {
            case UpdateOutcomeKind.UpdateAvailable when outcome.ReleasePage is not null:
                await OfferUpdateAsync(outcome);
                return;
            case UpdateOutcomeKind.UpToDate:
                ShowToast(_localizer["UpdateUpToDate"]);
                return;
            case UpdateOutcomeKind.Busy:
                ShowToast(_localizer["UpdateCheckBusy"]);
                return;
            case UpdateOutcomeKind.Error:
                ShowToast(string.Format(_localizer["UpdateCheckError"], outcome.Error));
                return;
        }
    }

    private async Task OfferUpdateAsync(UpdateOutcome outcome)
    {
        if (outcome.ReleasePage is null)
            return;

        string message = string.Format(
            _localizer["UpdateAvailableMessage"],
            outcome.Version,
            outcome.CurrentVersion);
        if (!_dialogService.PromptUpdate(message))
            return;

        // Без доверенного ассета или сервисов обновления остаётся ручной путь через страницу релиза.
        if (outcome.InstallerUrl is null
            || outcome.Version is null
            || _updateDownloader is null
            || _updateLauncher is null
            || _applicationLifetime is null)
        {
            _urlOpener.Open(outcome.ReleasePage);
            return;
        }

        try
        {
            ShowToast(_localizer["UpdateDownloading"]);
            string setupPath = await _updateDownloader.DownloadAsync(
                outcome.InstallerUrl,
                outcome.Version,
                progress: null,
                _lifetimeCancellation.Token);
            if (_disposed)
                return;

            string confirmMessage = string.Format(_localizer["UpdateRestartMessage"], outcome.Version);
            if (!_dialogService.Confirm(confirmMessage))
                return;

            _updateLauncher.Start(setupPath);
            _applicationLifetime.Shutdown();
        }
        catch (OperationCanceledException) when (_disposed)
        {
            // The launcher is closing.
        }
        catch (Exception exception)
        {
            ShowToast(string.Format(_localizer["UpdateInstallError"], exception.Message));
        }
    }

    /// <summary>
    /// Тихая проверка обновлений при старте окна: есть обновление — тот же диалог скачивания,
    /// что у кнопки; актуально или неполадки сети — молчим (тост на каждый запуск — спам,
    /// офлайн-старт — штатная ситуация). Исключения гасим: фоновая проверка не должна ронять запуск.
    /// </summary>
#pragma warning disable S2325 // Debug-ветка намеренно делает метод no-op; анализ видит только её.
#pragma warning disable S3626 // return после await в Debug-ветке намеренно завершает метод.
    public async Task CheckForUpdatesOnStartupAsync()
    {
#if DEBUG
        // Debug-сборка не показывает стартовый update-диалог: он мешает ручной UI-проверке.
        // Ручная проверка (Ctrl+U) по-прежнему работает и показывает тот же диалог.
        await Task.CompletedTask;
        return;
#else
        if (_disposed) return;
        try
        {
            UpdateOutcome outcome = await _updateService.CheckAsync(manualCheck: false, _lifetimeCancellation.Token);
            if (_disposed) return;
            if (outcome is not { Kind: UpdateOutcomeKind.UpdateAvailable, ReleasePage: not null })
                return;

            await OfferUpdateAsync(outcome);
        }
        catch (OperationCanceledException) when (_disposed)
        {
            // The launcher is closing.
        }
#endif
    }
#pragma warning restore S3626
#pragma warning restore S2325

    /// <summary>Открывает страницу issues репозитория (помощь и баги) в браузере.</summary>
    [RelayCommand]
    private void OpenSupport() => _urlOpener.Open(ProductIdentity.SupportUrl);

    /// <summary>Открывает страницу спонсорства в браузере.</summary>
    [RelayCommand]
    private void OpenSponsor() => _urlOpener.Open(ProductIdentity.SponsorUrl);

    partial void OnMainLayoutChanged(MainLayout value) => _windowSettings?.MainLayout = value;

    partial void OnListFractionChanged(double value)
    {
        var clamped = double.IsNaN(value) ? 0.30 : Math.Clamp(value, 0.1, 0.9);
        if (Math.Abs(clamped - value) > 0.0001 || double.IsNaN(value))
        {
            ListFraction = clamped;
            return;
        }

        _windowSettings?.ListFraction = value;
    }

    partial void OnIsRevitRunningChanged(bool value) => RefreshSnapshot();

    partial void OnIsRevitWarningDismissedChanged(bool value) => RefreshSnapshot();

    partial void OnColorSchemeSearchTextChanged(string value) => RefreshColorSchemeFilter();

    partial void OnFontSearchTextChanged(string value) => RefreshFontFilter();

    private void SyncRevitState()
    {
        IsRevitRunning = _guard.IsRunning;
        if (!IsRevitRunning)
            IsRevitWarningDismissed = false;
    }

    private void RefreshSnapshot() => OnPropertyChanged((string?)null);

    /// <inheritdoc />
    public override string ToString() =>
        $"Main(Layout={MainLayout}, Split={ListFraction:0.##}, Theme={ThemeMode}, ColorScheme={CurrentColorSchemeId}, Scale={AppScalePercent}%)";
}
