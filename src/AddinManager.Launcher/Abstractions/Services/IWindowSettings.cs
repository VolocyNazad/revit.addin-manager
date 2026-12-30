using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>
/// Хранит раскладку лаунчера, режим редактора, доли разделения и границы окна между запусками.
/// </summary>
public interface IWindowSettings
{
    /// <summary>Возвращает или задаёт основную раскладку.</summary>
    MainLayout MainLayout { get; set; }

    /// <summary>Возвращает или задаёт режим редактора.</summary>
    EditorMode EditorMode { get; set; }

    /// <summary>Возвращает или задаёт долю разделения между списком файлов и редактором.</summary>
    double ListFraction { get; set; }

    /// <summary>Возвращает или задаёт долю разделения между записями и деталями.</summary>
    double EntriesFraction { get; set; }

    /// <summary>Возвращает или задаёт восстановленную ширину окна.</summary>
    double WindowWidth { get; set; }

    /// <summary>Возвращает или задаёт восстановленную высоту окна.</summary>
    double WindowHeight { get; set; }

    /// <summary>Возвращает или задаёт, было ли окно развёрнуто.</summary>
    bool IsWindowMaximized { get; set; }
}
