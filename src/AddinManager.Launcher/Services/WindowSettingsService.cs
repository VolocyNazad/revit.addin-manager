using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Services;

/// <summary>Сериализуемые настройки раскладки, режима редактора и границ окна.</summary>
public sealed record WindowSettings(
    MainLayout MainLayout,
    EditorMode EditorMode,
    double ListFraction,
    double EntriesFraction,
    double WindowWidth,
    double WindowHeight,
    bool IsWindowMaximized)
{
    /// <summary>Возвращает настройки по умолчанию, используемые при отсутствии действительного файла.</summary>
    public static WindowSettings Default { get; } = new(
        MainLayout: MainLayout.Split,
        EditorMode: EditorMode.Form,
        ListFraction: 0.30,
        EntriesFraction: 0.35,
        WindowWidth: 1250,
        WindowHeight: 720,
        IsWindowMaximized: false);
}

/// <summary>
/// Загружает, нормализует и сохраняет общие настройки раскладки окна. Недопустимые или
/// выходящие за диапазон значения заменяются значениями по умолчанию; при неудачной записи
/// выбор сохраняется в памяти.
/// </summary>
/// <param name="storagePath">Файл настроек или <see langword="null"/> для работы только в памяти.</param>
public sealed class WindowSettingsService(string? storagePath) : IWindowSettings, IDisposable
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly DebouncedSettingsWriter _writer = new();
    private WindowSettings _settings = Load(storagePath);

    /// <summary>Возвращает или задаёт основную раскладку.</summary>
    public MainLayout MainLayout
    {
        get => _settings.MainLayout;
        set
        {
            if (!Enum.IsDefined(value)) return;
            Update(_settings with { MainLayout = value });
        }
    }

    /// <summary>Возвращает или задаёт режим редактора.</summary>
    public EditorMode EditorMode
    {
        get => _settings.EditorMode;
        set
        {
            if (!Enum.IsDefined(value)) return;
            Update(_settings with { EditorMode = value });
        }
    }

    /// <summary>Возвращает или задаёт долю разделения между списком файлов и редактором.</summary>
    public double ListFraction
    {
        get => _settings.ListFraction;
        set => Update(_settings with { ListFraction = ClampFraction(value, _settings.ListFraction) });
    }

    /// <summary>Возвращает или задаёт долю разделения между записями и деталями.</summary>
    public double EntriesFraction
    {
        get => _settings.EntriesFraction;
        set => Update(_settings with { EntriesFraction = ClampFraction(value, _settings.EntriesFraction) });
    }

    /// <summary>Возвращает или задаёт восстановленную ширину окна.</summary>
    public double WindowWidth
    {
        get => _settings.WindowWidth;
        set => Update(_settings with
        {
            WindowWidth = double.IsFinite(value) && value >= 640 ? value : WindowSettings.Default.WindowWidth,
        });
    }

    /// <summary>Возвращает или задаёт восстановленную высоту окна.</summary>
    public double WindowHeight
    {
        get => _settings.WindowHeight;
        set => Update(_settings with
        {
            WindowHeight = double.IsFinite(value) && value >= 480 ? value : WindowSettings.Default.WindowHeight,
        });
    }

    /// <summary>Возвращает или задаёт, было ли окно развёрнуто.</summary>
    public bool IsWindowMaximized
    {
        get => _settings.IsWindowMaximized;
        set => Update(_settings with { IsWindowMaximized = value });
    }

    /// <inheritdoc />
    public void Dispose() => _writer.Dispose();

    private void Update(WindowSettings next)
    {
        if (next == _settings) return;
        _settings = next;
        if (string.IsNullOrWhiteSpace(storagePath)) return;
        try
        {
            string? directory = Path.GetDirectoryName(storagePath);
            if (directory is not null) Directory.CreateDirectory(directory);
            _writer.Schedule(storagePath, JsonSerializer.Serialize(_settings, SerializerOptions));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Settings are a convenience; the window stays usable when the file cannot be written.
        }
    }

    private static WindowSettings Load(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return WindowSettings.Default;
        try
        {
            if (!File.Exists(path)) return WindowSettings.Default;
            WindowSettings? saved = JsonSerializer.Deserialize<WindowSettings>(
                File.ReadAllText(path),
                SerializerOptions);
            return saved is null ? WindowSettings.Default : Normalize(saved);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            return WindowSettings.Default;
        }
    }

    private static WindowSettings Normalize(WindowSettings saved) => saved with
    {
        MainLayout = Enum.IsDefined(saved.MainLayout) ? saved.MainLayout : WindowSettings.Default.MainLayout,
        EditorMode = Enum.IsDefined(saved.EditorMode) ? saved.EditorMode : WindowSettings.Default.EditorMode,
        ListFraction = ClampFraction(saved.ListFraction, WindowSettings.Default.ListFraction),
        EntriesFraction = ClampFraction(saved.EntriesFraction, WindowSettings.Default.EntriesFraction),
        WindowWidth = double.IsFinite(saved.WindowWidth) && saved.WindowWidth >= 640
            ? saved.WindowWidth
            : WindowSettings.Default.WindowWidth,
        WindowHeight = double.IsFinite(saved.WindowHeight) && saved.WindowHeight >= 480
            ? saved.WindowHeight
            : WindowSettings.Default.WindowHeight,
    };

    private static double ClampFraction(double value, double fallback) =>
        double.IsFinite(value) ? Math.Clamp(value, 0.10, 0.90) : fallback;
}
