using AddinManager.Scaling.Abstractions;

namespace AddinManager.Scaling;

/// <summary>
/// Масштаб редактора разметки (AvalonEdit): процент кегля относительно базового размера,
/// независимый от масштаба интерфейса. Файл выбора лежит рядом с остальными настройками:
/// битый или недоступный файл даёт <see cref="DefaultPercent"/>, а неудачная запись оставляет
/// масштаб в памяти — настройки это удобство, поэтому оба случая тихие.
/// </summary>
/// <param name="storagePath">Файл выбора масштаба редактора.</param>
public sealed class EditorScaleService(string storagePath) : IEditorScaleService
{
    /// <summary>Масштаб по умолчанию — 100 %.</summary>
    public const int DefaultPercent = 100;

    /// <summary>Минимальный допустимый масштаб — 75 %.</summary>
    public const int MinimumPercent = 75;

    /// <summary>Максимальный допустимый масштаб — 200 %.</summary>
    public const int MaximumPercent = 200;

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
