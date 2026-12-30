namespace AddinManager.Core.Abstractions;

/// <summary>
/// Единый источник общепродуктовой идентичности: названия поставщика, продукта и репозитория,
/// адреса GitHub, имена MSI-ресурсов и имена синхронизации Windows.
/// </summary>
/// <remarks>
/// Составление путей остаётся за владеющим модулем (лаунчер строит пути <c>%APPDATA%</c> и
/// <c>%LOCALAPPDATA%</c>, установщик — пути Program Files); этот тип хранит только общие сегменты
/// и имена. Файл подключается как связанный исходник в установщик и конвейер сборки, которые
/// являются отдельными единицами сборки и не ссылаются на Core.
/// </remarks>
public static class ProductIdentity
{
    /// <summary>Возвращает сегмент папки данных пользователя внутри <c>LocalApplicationData</c> и <c>ApplicationData</c>.</summary>
    public const string CompanyDirectoryName = "Volocy";

    /// <summary>Возвращает сегмент папки продукта внутри папки компании.</summary>
    public const string ProductDirectoryName = "Revit.AddinManager";

    /// <summary>Возвращает имя продукта, используемое для MSI и раздела «Программы и компоненты».</summary>
    public const string ProductName = "Revit.AddinManager";

    /// <summary>Возвращает читаемое человеком имя, используемое для ярлыков и главного окна.</summary>
    public const string DisplayName = "Revit Addin Manager";

    /// <summary>Возвращает название поставщика, используемое для общесистемного каталога установки и производителя MSI.</summary>
    public const string InstallVendor = "VolocyNazad";

    /// <summary>Возвращает имя сборки лаунчера.</summary>
    public const string LauncherAssemblyName = "AddinManager.Launcher";

    /// <summary>Возвращает имя исполняемого файла лаунчера.</summary>
    public const string LauncherExecutableName = "AddinManager.Launcher.exe";

    /// <summary>Возвращает имя сборки генератора установщика.</summary>
    public const string InstallerAssemblyName = "Revit.AddinManager.Installer";

    /// <summary>Возвращает имя исполняемого файла генератора установщика.</summary>
    public const string InstallerExecutableName = "Revit.AddinManager.Installer.exe";

    /// <summary>Возвращает имя папки логов лаунчера внутри папки данных продукта.</summary>
    public const string LogsFolderName = "logs";

    /// <summary>Возвращает имя ротируемого файла логов лаунчера.</summary>
    public const string LauncherLogFileName = "launcher-.log";

    /// <summary>Возвращает имя файла выбора языка внутри папки настроек продукта.</summary>
    public const string LanguageFileName = "language.txt";

    /// <summary>Возвращает имя файла выбора цветовой схемы внутри папки настроек продукта.</summary>
    public const string ColorSchemeFileName = "color-scheme.txt";

    /// <summary>Возвращает имя файла выбора режима темы внутри папки настроек продукта.</summary>
    public const string ThemeFileName = "theme.txt";

    /// <summary>Возвращает имя файла настроек шрифта внутри папки настроек продукта.</summary>
    public const string FontSettingsFileName = "fonts.json";

    /// <summary>Возвращает имя файла выбора масштаба интерфейса внутри папки настроек продукта.</summary>
    public const string ScaleFileName = "scale.txt";

    /// <summary>Возвращает имя файла выбора масштаба редактора разметки внутри папки настроек продукта.</summary>
    public const string EditorScaleFileName = "editor-scale.txt";

    /// <summary>Возвращает имя файла фильтров, сортировки и группировки списка внутри папки настроек продукта.</summary>
    public const string ListFiltersFileName = "list-filters.json";

    /// <summary>Возвращает имя файла настроек окна и раскладки внутри папки настроек продукта.</summary>
    public const string WindowSettingsFileName = "window-settings.json";

    /// <summary>Возвращает префикс имени MSI-ресурса релиза.</summary>
    public const string MsiAssetPrefix = "RevitAddinManager-";

    /// <summary>Возвращает расширение MSI-ресурса релиза.</summary>
    public const string MsiAssetExtension = ".msi";

    /// <summary>Возвращает имя сборки загрузчика установки.</summary>
    public const string SetupAssemblyName = "Revit.AddinManager.Setup";

    /// <summary>Возвращает имя исполняемого файла загрузчика установки.</summary>
    public const string SetupExecutableName = "Revit.AddinManager.Setup.exe";

    /// <summary>Возвращает префикс имени ресурса релиза загрузчика установки.</summary>
    public const string SetupAssetPrefix = "RevitAddinManager-Setup-";

    /// <summary>Возвращает расширение ресурса релиза загрузчика установки.</summary>
    public const string SetupAssetExtension = ".exe";

    /// <summary>Возвращает имя мьютекса одного экземпляра, уточнённое локальным сеансом Windows.</summary>
    public const string MutexName = @"Local\Volocy.Revit.AddinManager.SingleInstance";

    /// <summary>Возвращает имя события активации, используемое для восстановления первого экземпляра.</summary>
    public const string ActivationEventName = @"Local\Volocy.Revit.AddinManager.ShowFirstInstance";

    /// <summary>Возвращает имя организации GitHub, владеющей репозиторием.</summary>
    public const string GitHubOrganization = "VolocyNazad";

    /// <summary>Возвращает имя репозитория GitHub.</summary>
    public const string GitHubRepository = "revit.addin-manager";

    /// <summary>Возвращает публичный хост GitHub.</summary>
    public const string GitHubHost = "github.com";

    /// <summary>Возвращает абсолютный HTTPS-адрес репозитория GitHub.</summary>
    public static string RepositoryUrl => $"https://{GitHubHost}/{GitHubOrganization}/{GitHubRepository}";

    /// <summary>Возвращает абсолютный HTTPS-адрес трекера задач.</summary>
    public static string SupportUrl => $"{RepositoryUrl}/issues";

    /// <summary>Возвращает абсолютный HTTPS-адрес страницы спонсорства автора.</summary>
    public static string SponsorUrl => $"https://{GitHubHost}/sponsors/{GitHubOrganization}";

    /// <summary>Возвращает абсолютный HTTPS-адрес страницы релизов.</summary>
    public static string ReleasesUrl => $"{RepositoryUrl}/releases";

    /// <summary>Возвращает конечную точку GitHub API для последнего стабильного релиза.</summary>
    public static string LatestReleaseApiUrl =>
        $"https://api.{GitHubHost}/repos/{GitHubOrganization}/{GitHubRepository}/releases/latest";

    /// <summary>Возвращает публичную страницу последнего релиза, которая перенаправляет на его тег.</summary>
    public static string LatestReleasePageUrl => $"{ReleasesUrl}/latest";

    /// <summary>Строит базовое имя MSI-файла (без расширения) для стабильной версии.</summary>
    /// <param name="version">Текст стабильной версии, например <c>1.5.0</c>.</param>
    /// <returns>Префикс имени файла и версию.</returns>
    public static string GetMsiBaseName(string version) => $"{MsiAssetPrefix}{version}";

    /// <summary>Строит имя MSI-ресурса релиза для стабильной версии.</summary>
    /// <param name="version">Текст стабильной версии, например <c>1.5.0</c>.</param>
    /// <returns>Точное имя ресурса релиза, включая расширение.</returns>
    public static string GetMsiAssetName(string version) => $"{GetMsiBaseName(version)}{MsiAssetExtension}";

    /// <summary>Строит имя ресурса релиза загрузчика установки для стабильной версии.</summary>
    /// <param name="version">Текст стабильной версии, например <c>1.5.0</c>.</param>
    /// <returns>Точное имя ресурса релиза, включая расширение.</returns>
    public static string GetSetupAssetName(string version) => $"{SetupAssetPrefix}{version}{SetupAssetExtension}";
}
