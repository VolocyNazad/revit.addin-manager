using System.Windows;
using AddinManager.Launcher.Interop;

namespace AddinManager.Launcher.Tests.Interop;

/// <summary>
/// Максимизированное окно должно занимать рабочую область монитора, а не весь монитор: иначе
/// нижняя полоса окна уходит под панель задач (см. MaximizedBounds).
/// </summary>
public sealed class MaximizedBoundsTests
{
    public static readonly TheoryData<Int32Rect, Int32Rect, Int32Rect> Cases = new()
    {
        { new Int32Rect(0, 0, 1920, 1080), new Int32Rect(0, 0, 1920, 1080), new Int32Rect(0, 0, 1920, 1080) },
        { new Int32Rect(0, 0, 1920, 1080), new Int32Rect(0, 0, 1920, 1040), new Int32Rect(0, 0, 1920, 1040) },
        { new Int32Rect(0, 0, 1920, 1080), new Int32Rect(0, 40, 1920, 1040), new Int32Rect(0, 40, 1920, 1040) },
        { new Int32Rect(0, 0, 1920, 1080), new Int32Rect(80, 0, 1840, 1080), new Int32Rect(80, 0, 1840, 1080) },
        { new Int32Rect(1920, 0, 2560, 1440), new Int32Rect(1920, 0, 2560, 1400), new Int32Rect(0, 0, 2560, 1400) },
        { new Int32Rect(-1920, 0, 1920, 1080), new Int32Rect(-1920, 0, 1920, 1040), new Int32Rect(0, 0, 1920, 1040) },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void FromMonitor_ReturnsWorkAreaRelativeToMonitor(Int32Rect monitor, Int32Rect workArea, Int32Rect expected)
    {
        Assert.Equal(expected, MaximizedBounds.FromMonitor(monitor, workArea));
    }
}
