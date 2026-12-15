using System.Globalization;
using System.IO;
using AddinManager.Scaling.Abstractions;

namespace AddinManager.Scaling;

/// <summary>
/// Выбор масштаба интерфейса хранится в файле рядом с темой и языком: путь собирает композиция.
/// Битый или недоступный файл даёт <see cref="DefaultPercent"/>, а неудачная запись оставляет
/// масштаб в памяти — настройки это удобство, поэтому оба случая тихие.
/// </summary>
/// <param name="storagePath">Файл выбора масштаба.</param>
public sealed class AppScaleService(string storagePath) : IAppScaleService
{
    /// <summary>Масштаб по умолчанию — 100 %.</summary>
    public const int DefaultPercent = 100;

    /// <summary>Минимальный допустимый масштаб — 75 %.</summary>
    public const int MinimumPercent = 75;

    /// <summary>Максимальный допустимый масштаб — 125 %.</summary>
    public const int MaximumPercent = 125;

    private int? _cached;

    /// <inheritdoc />
    public int ScalePercent => _cached ??= Load();

    /// <inheritdoc />
    public double ScaleFactor => ScalePercent / 100.0;

    /// <inheritdoc />
    public void SetScalePercent(int percent)
    {
        _cached = Math.Clamp(percent, MinimumPercent, MaximumPercent);

        try
        {
            string? directory = Path.GetDirectoryName(storagePath);
            if (directory is not null)
                Directory.CreateDirectory(directory);

            File.WriteAllText(storagePath, _cached.Value.ToString(CultureInfo.InvariantCulture));
        }
        catch (IOException)
        {
            // Настройки — удобство, а не данные: без записи масштаб просто не запомнится.
        }
        catch (UnauthorizedAccessException)
        {
            // Нет прав на запись — масштаб остаётся выбранным до конца сеанса.
        }
    }

    private int Load()
    {
        try
        {
            if (File.Exists(storagePath)
                && int.TryParse(
                    File.ReadAllText(storagePath).Trim(),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int percent)
                && percent is >= MinimumPercent and <= MaximumPercent)
                return percent;
        }
        catch (IOException)
        {
            // Битый или недоступный файл выбора — откатываемся к 100 % ниже.
        }
        catch (UnauthorizedAccessException)
        {
            // Нет прав на чтение — откатываемся к 100 % ниже.
        }

        return DefaultPercent;
    }
}
