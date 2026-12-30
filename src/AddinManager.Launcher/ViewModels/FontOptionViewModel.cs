namespace AddinManager.Launcher.ViewModels;

/// <summary>Одна строка установленного семейства шрифтов в выборе шрифта.</summary>
/// <param name="Name">Имя семейства шрифтов.</param>
/// <param name="IsSelected">Выбран ли этот шрифт в данный момент для активной цели шрифта.</param>
public sealed record FontOptionViewModel(string Name, bool IsSelected);
