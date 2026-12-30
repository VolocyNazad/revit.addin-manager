using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Выполняет одну защищённую проверку обновлений с таймаутом и классифицирует её результат.</summary>
public interface IUpdateService
{
    /// <summary>Проверяет наличие обновлений без наложения на другую выполняющуюся проверку.</summary>
    /// <param name="manualCheck">Указал ли пользователь проверку явно.</param>
    /// <param name="cancellationToken">Отменяет проверку при закрытии лаунчера.</param>
    /// <returns>Классифицированный результат обновления.</returns>
    Task<UpdateOutcome> CheckAsync(bool manualCheck, CancellationToken cancellationToken = default);
}
