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
    public int ScalePercent =>
        _cached ??= PercentSettingFile.Read(storagePath, DefaultPercent, MinimumPercent, MaximumPercent);

    /// <inheritdoc />
    public double ScaleFactor => ScalePercent / 100.0;

    /// <inheritdoc />
    public void SetScalePercent(int percent)
    {
        _cached = Math.Clamp(percent, MinimumPercent, MaximumPercent);
        PercentSettingFile.Write(storagePath, _cached.Value);
    }
}
