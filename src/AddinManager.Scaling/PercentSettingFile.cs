using System.Globalization;
using System.IO;

namespace AddinManager.Scaling;

/// <summary>
/// Файл настройки одним целым процентом: общий механизм для масштаба интерфейса и масштаба
/// редактора. Битый или недоступный файл даёт значение по умолчанию, а неудачная запись
/// оставляет выбор в памяти — настройки это удобство, поэтому оба случая тихие.
/// </summary>
internal static class PercentSettingFile
{
    /// <summary>Читает процент из файла или возвращает значение по умолчанию вне диапазона.</summary>
    internal static int Read(string storagePath, int defaultPercent, int minimumPercent, int maximumPercent)
    {
        if (string.IsNullOrWhiteSpace(storagePath)) return defaultPercent;
        try
        {
            if (File.Exists(storagePath)
                && int.TryParse(
                    File.ReadAllText(storagePath).Trim(),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int percent)
                && percent >= minimumPercent
                && percent <= maximumPercent)
                return percent;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // A missing or unwritable settings file keeps the previous value.
        }

        return defaultPercent;
    }

    /// <summary>Пишет процент в файл, создавая каталог настроек при необходимости.</summary>
    internal static void Write(string storagePath, int percent)
    {
        if (string.IsNullOrWhiteSpace(storagePath)) return;
        try
        {
            string? directory = Path.GetDirectoryName(storagePath);
            if (directory is not null)
                Directory.CreateDirectory(directory);

            File.WriteAllText(storagePath, percent.ToString(CultureInfo.InvariantCulture));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // A missing or unwritable settings file keeps the previous value.
        }
    }
}
