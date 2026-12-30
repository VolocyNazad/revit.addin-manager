using System.Windows;

namespace AddinManager.Launcher.Converters;

/// <summary>Общее правило видимости: <c>ConverterParameter="Invert"</c> инвертирует оба исхода.</summary>
internal static class VisibilityConversion
{
    internal static Visibility FromFlag(bool flag, object? parameter) =>
        flag != IsInverted(parameter) ? Visibility.Visible : Visibility.Collapsed;

    private static bool IsInverted(object? parameter) =>
        string.Equals(parameter as string, "Invert", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Общие значения непрозрачности для вида переключателя активен/неактивен.</summary>
internal static class OpacityConversion
{
    internal const double Active = 1.0;
    internal const double Inactive = 0.45;
}
