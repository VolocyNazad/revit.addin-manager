using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>
/// Возвращает заданный результат проверки обновлений, не трогая сеть: тест проверяет поведение
/// <see cref="MainViewModel"/>, а не сам чекер.
/// </summary>
public sealed class FakeUpdateChecker : IUpdateChecker
{
    /// <summary>Результат, который вернёт следующий <see cref="CheckAsync"/>.</summary>
    public UpdateCheckResult Result { get; set; } =
        new(false, null, null, "1.0.0.0", null);

    /// <summary>Получает или задаёт необязательный асинхронный обработчик, переопределяющий <see cref="Result"/>.</summary>
    public Func<CancellationToken, Task<UpdateCheckResult>>? Handler { get; set; }

    /// <inheritdoc />
    public Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default) =>
        Handler is null ? Task.FromResult(Result) : Handler(cancellationToken);
}
