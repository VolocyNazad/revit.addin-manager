using AddinManager.Scaling;
using AddinManager.Scaling.Abstractions;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Масштаб интерфейса в памяти, без файла: <see cref="IAppScaleService"/> для тестов ViewModel.</summary>
public sealed class FakeAppScaleService : IAppScaleService
{
    /// <inheritdoc />
    public int ScalePercent { get; private set; } = AppScaleService.DefaultPercent;

    /// <inheritdoc />
    public double ScaleFactor => ScalePercent / 100.0;

    /// <inheritdoc />
    public void SetScalePercent(int percent) =>
        ScalePercent = Math.Clamp(percent, AppScaleService.MinimumPercent, AppScaleService.MaximumPercent);
}
