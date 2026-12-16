namespace AddinManager.Scaling.Abstractions;

/// <summary>
/// Масштаб редактора разметки: процент кегля относительно базового размера, сохраняемый
/// выбор и коэффициент. Независим от масштаба интерфейса; реализация заменяема через DI.
/// </summary>
public interface IEditorScaleService
{
    /// <summary>Выбранный масштаб редактора в процентах (100 — базовый кегль).</summary>
    int ScalePercent { get; }

    /// <summary>Коэффициент масштаба редактора: <see cref="ScalePercent"/> / 100.</summary>
    double ScaleFactor { get; }

    /// <summary>Выбрать и сохранить масштаб редактора; значение ограничивается допустимым диапазоном.</summary>
    /// <param name="percent">Желаемый масштаб в процентах.</param>
    void SetScalePercent(int percent);
}
