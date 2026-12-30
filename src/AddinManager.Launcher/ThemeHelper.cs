using Microsoft.Win32;

namespace AddinManager.Launcher
{
    /// <summary>
    /// Вспомогательные средства для темы
    /// </summary>
    internal static class ThemeHelper
    {

        public static bool IsSystemDark() =>
            Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme",
                1) is 0;
    }
}