namespace AddinManager.Launcher.ViewModels;

/// <summary>Пункт меню масштаба интерфейса: процент и его подпись для заголовка пункта.</summary>
/// <param name="percent">Масштаб в процентах.</param>
public sealed class ScaleOptionViewModel(int percent)
{
    /// <summary>Масштаб в процентах, который передаётся в команду выбора.</summary>
    public int Percent { get; } = percent;

    /// <summary>Подпись пункта меню, например <c>150%</c>.</summary>
    public string Label { get; } = $"{percent}%";

    /// <inheritdoc />
    public override string ToString() => Label;
}
