using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Services;

/// <summary>Serializable layout, editor mode and window bounds settings.</summary>
public sealed record WindowSettings(
    MainLayout MainLayout,
    EditorMode EditorMode,
    double ListFraction,
    double EntriesFraction,
    double WindowWidth,
    double WindowHeight,
    bool IsWindowMaximized)
{
    /// <summary>Gets the default settings used when no valid file exists.</summary>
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
/// Loads, normalizes and persists the shared window layout settings. Invalid or out-of-range
/// values fall back to defaults; a failed write keeps the in-memory choice.
/// </summary>
/// <param name="storagePath">The settings file, or <see langword="null"/> for in-memory use.</param>
public sealed class WindowSettingsService(string? storagePath) : IWindowSettings, IDisposable
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly DebouncedSettingsWriter _writer = new();
    private WindowSettings _settings = Load(storagePath);

    /// <summary>Gets or sets the main layout.</summary>
    public MainLayout MainLayout
    {
        get => _settings.MainLayout;
        set
        {
            if (!Enum.IsDefined(value)) return;
            Update(_settings with { MainLayout = value });
        }
    }

    /// <summary>Gets or sets the editor mode.</summary>
    public EditorMode EditorMode
    {
        get => _settings.EditorMode;
        set
        {
            if (!Enum.IsDefined(value)) return;
            Update(_settings with { EditorMode = value });
        }
    }

    /// <summary>Gets or sets the files/editor split fraction.</summary>
    public double ListFraction
    {
        get => _settings.ListFraction;
        set => Update(_settings with { ListFraction = ClampFraction(value, _settings.ListFraction) });
    }

    /// <summary>Gets or sets the entries/detail split fraction.</summary>
    public double EntriesFraction
    {
        get => _settings.EntriesFraction;
        set => Update(_settings with { EntriesFraction = ClampFraction(value, _settings.EntriesFraction) });
    }

    /// <summary>Gets or sets the restored window width.</summary>
    public double WindowWidth
    {
        get => _settings.WindowWidth;
        set => Update(_settings with
        {
            WindowWidth = double.IsFinite(value) && value >= 640 ? value : WindowSettings.Default.WindowWidth,
        });
    }

    /// <summary>Gets or sets the restored window height.</summary>
    public double WindowHeight
    {
        get => _settings.WindowHeight;
        set => Update(_settings with
        {
            WindowHeight = double.IsFinite(value) && value >= 480 ? value : WindowSettings.Default.WindowHeight,
        });
    }

    /// <summary>Gets or sets whether the window was maximized.</summary>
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
