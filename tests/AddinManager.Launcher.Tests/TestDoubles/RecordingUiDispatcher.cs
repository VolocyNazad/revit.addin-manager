using System.Windows.Threading;
using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>
/// Выполняет действие немедленно и синхронно (тестам не нужен настоящий WPF
/// <see cref="Dispatcher"/>/поток UI), но считает вызовы — так тест
/// может убедиться, что маршалинг вообще происходит через этот сервис, а не мимо него.
/// </summary>
public sealed class RecordingUiDispatcher : IUiDispatcher
{
    /// <summary>Сколько раз вызвали <see cref="Invoke"/>.</summary>
    public int InvokeCount { get; private set; }

    /// <summary>Сколько раз вызвали <see cref="Post"/>.</summary>
    public int PostCount { get; private set; }

    /// <inheritdoc />
    public void Invoke(Action action)
    {
        InvokeCount++;
        action();
    }

    /// <inheritdoc />
    public void Post(Action action)
    {
        // Очереди нет: выполняем сразу, чтобы тест увидел результат уведомления.
        PostCount++;
        action();
    }
}
