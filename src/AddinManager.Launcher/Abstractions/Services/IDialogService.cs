using AddinManager.Core.Manifests;
using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>
/// Вопросы пользователю с блокирующим ответом. Реализация заменяема через DI
/// (тесты отвечают сами, без окон).
/// </summary>
public interface IDialogService
{
    /// <summary>Просит подтвердить необратимое действие.</summary>
    /// <param name="message">Текст вопроса (уже локализован вызывающим).</param>
    /// <returns><see langword="true"/> — подтверждено.</returns>
    bool Confirm(string message);

    /// <summary>Просит подтвердить действие с особыми подписями кнопок.</summary>
    /// <param name="message">Текст вопроса (уже локализован вызывающим).</param>
    /// <param name="yesLabel">Подпись кнопки согласия (уже локализована вызывающим).</param>
    /// <param name="noLabel">Подпись кнопки отказа (уже локализована вызывающим).</param>
    /// <returns><see langword="true"/> — подтверждено.</returns>
    bool Confirm(string message, string yesLabel, string noLabel);

    /// <summary>Просит параметры нового файла.</summary>
    /// <returns>Параметры или <see langword="null"/> — отменили.</returns>
    NewFileOptions? PromptNewFile();

    /// <summary>Просит тип новой записи.</summary>
    /// <returns>Тип или <see langword="null"/> — отменили.</returns>
    AddinEntryType? PromptNewEntry();

    /// <summary>Просит цель для перемещения или копирования файла.</summary>
    /// <param name="request">Файл и тип операции.</param>
    /// <returns>Выбранная цель или <see langword="null"/> — отменили.</returns>
    MoveCopyOptions? PromptMoveCopy(MoveCopyRequest request);

    /// <summary>Показывает новость о новой версии и предлагает обновиться.</summary>
    /// <param name="message">Текст новости (уже локализован вызывающим).</param>
    /// <returns><see langword="true"/> — пользователь согласился обновиться.</returns>
    bool PromptUpdate(string message);
}
