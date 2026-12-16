using AddinManager.Scaling;
using AddinManager.Scaling.Abstractions;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Масштаб редактора в памяти, без файла: <see cref="IEditorScaleService"/> для тестов ViewModel.</summary>
public sealed class FakeEditorScaleService : IEditorScaleService
{
    /// <inheritdoc />
    public int ScalePercent { get; private set; } = EditorScaleService.DefaultPercent;

    /// <inheritdoc />
    public double ScaleFactor => ScalePercent / 100.0;

    /// <inheritdoc />
    public void SetScalePercent(int percent) =>
        ScalePercent = Math.Clamp(percent, EditorScaleService.MinimumPercent, EditorScaleService.MaximumPercent);
}
