namespace AddinManager.Scaling.Abstractions;

/// <summary>
/// Масштаб интерфейса лаунчера: процент, сохранение выбора и коэффициент раскладки.
/// Реализация заменяема через DI.
/// </summary>
public interface IAppScaleService
{
    /// <summary>Выбранный масштаб интерфейса в процентах (100 — базовый размер).</summary>
    int ScalePercent { get; }

    /// <summary>Коэффициент масштаба для раскладки: <see cref="ScalePercent"/> / 100.</summary>
    double ScaleFactor { get; }

    /// <summary>Выбрать и сохранить масштаб; значение ограничивается допустимым диапазоном.</summary>
    /// <param name="percent">Желаемый масштаб в процентах.</param>
    void SetScalePercent(int percent);
}
