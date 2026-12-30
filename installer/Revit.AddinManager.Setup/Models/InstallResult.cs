namespace Revit.AddinManager.Setup.Models;

/// <summary>Результат запуска установки.</summary>
public enum InstallOutcome
{
    /// <summary>MSI-пакет успешно завершён.</summary>
    Success,

    /// <summary>MSI-пакет успешно завершён и требует перезагрузки.</summary>
    SuccessRebootRequired,

    /// <summary>MSI-пакет был отменён до завершения.</summary>
    Canceled,

    /// <summary>Установка не выполнена.</summary>
    Failed,
}

/// <summary>Результат, возвращаемый службой установки.</summary>
/// <param name="Outcome">Результат установки.</param>
/// <param name="ExitCode">Код выхода процесса, если доступен.</param>
/// <param name="ErrorMessage">Сообщение об ошибке для пользователя при неудачном запуске.</param>
public sealed record InstallResult(InstallOutcome Outcome, int? ExitCode = null, string? ErrorMessage = null);
