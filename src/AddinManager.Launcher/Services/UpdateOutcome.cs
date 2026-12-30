namespace AddinManager.Launcher.Services;

/// <summary>Классифицирует результат одной проверки обновлений лаунчера.</summary>
public enum UpdateOutcomeKind
{
    /// <summary>Действие, видимое пользователю, не требуется.</summary>
    Ignore,

    /// <summary>Пользователю можно предложить доверенную страницу релиза.</summary>
    UpdateAvailable,

    /// <summary>Текущая версия актуальна.</summary>
    UpToDate,

    /// <summary>Проверка не удалась, и пользователь должен увидеть причину.</summary>
    Error,

    /// <summary>Другая проверка обновлений уже выполняется.</summary>
    Busy
}

/// <summary>Описывает результат одной проверки обновлений, видимый пользователю.</summary>
/// <param name="Kind">Классифицированный результат.</param>
/// <param name="Version">Доступная версия, если обновление доступно.</param>
/// <param name="CurrentVersion">Установленная версия, сообщённая проверяющим компонентом.</param>
/// <param name="ReleasePage">Доверенная страница релиза, если обновление доступно.</param>
/// <param name="Error">Причина отказа, если проверка не удалась.</param>
/// <param name="InstallerUrl">Доверенный URL установщика, если возможно обновление из приложения.</param>
public sealed record UpdateOutcome(
    UpdateOutcomeKind Kind,
    string? Version = null,
    string? CurrentVersion = null,
    string? ReleasePage = null,
    string? Error = null,
    string? InstallerUrl = null);
