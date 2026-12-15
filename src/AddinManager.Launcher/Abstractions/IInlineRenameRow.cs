namespace AddinManager.Launcher.Abstractions;

/// <summary>
/// Строка, которую можно переименовать прямо в списке: поведение поля ввода
/// <c>InlineRenameBehavior</c> не знает конкретную ViewModel и работает через этот контракт.
/// </summary>
public interface IInlineRenameRow
{
    /// <summary>Строка сейчас находится в режиме переименования.</summary>
    bool IsRenaming { get; }

    /// <summary>Сохранить введённое имя.</summary>
    void CommitRename();

    /// <summary>Отменить переименование и вернуть прежнее имя.</summary>
    void CancelRename();
}
