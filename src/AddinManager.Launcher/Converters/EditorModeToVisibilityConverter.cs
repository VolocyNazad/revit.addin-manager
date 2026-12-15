using System.Collections.Concurrent;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Converters;

/// <summary>
/// Возвращает <see cref="Visibility.Visible"/>, если <see cref="EditorMode"/> в value входит
/// в набор режимов, перечисленных через запятую в parameter (например "Form,EntriesForm"),
/// иначе <see cref="Visibility.Collapsed"/>.
/// </summary>
public sealed class EditorModeToVisibilityConverter : IValueConverter
{
    private static readonly ConcurrentDictionary<string, EditorMode[]> ModesCache = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not EditorMode mode || parameter is not string modes)
            return Visibility.Collapsed;

        if (!ModesCache.TryGetValue(modes, out EditorMode[]? parsed))
        {
            parsed = ParseModes(modes);
            ModesCache.TryAdd(modes, parsed);
        }

        return Array.IndexOf(parsed, mode) >= 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <inheritdoc />
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static EditorMode[] ParseModes(string modes)
    {
        List<EditorMode> parsed = [];
        foreach (string name in modes.Split(','))
        {
            if (Enum.TryParse<EditorMode>(name.Trim(), out EditorMode candidate))
                parsed.Add(candidate);
        }

        return [.. parsed];
    }
}
