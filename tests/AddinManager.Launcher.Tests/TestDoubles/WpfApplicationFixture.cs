using System.Runtime.ExceptionServices;
using System.Windows.Threading;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>
/// Одно <see cref="App"/> на тестовый процесс: WPF не разрешает создать второе приложение в
/// том же AppDomain. Все обращения к ресурсам и видам идут через STA-поток диспетчера.
/// </summary>
public sealed class WpfApplicationFixture : IDisposable
{
    private readonly Dispatcher _dispatcher;
    private readonly Thread _thread;
    private readonly ManualResetEventSlim _ready = new();

    /// <summary>Создаёт приложение и запускает его диспетчер на STA-потоке.</summary>
    public WpfApplicationFixture()
    {
        Dispatcher? dispatcher = null;
        _thread = new Thread(() =>
        {
            var application = new App();
            application.InitializeComponent();
            dispatcher = Dispatcher.CurrentDispatcher;
            _ready.Set();
            Dispatcher.Run();
        })
        {
            IsBackground = true,
        };

        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
        _ready.Wait();
        _dispatcher = dispatcher!;
    }

    /// <summary>Выполняет действие в потоке диспетчера приложения и пробрасывает его ошибку.</summary>
    public void Run(Action action)
    {
        Exception? failure = null;
        _dispatcher.Invoke(() =>
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });

        if (failure is not null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _dispatcher.InvokeShutdown();
        _thread.Join(TimeSpan.FromSeconds(5));
        _ready.Dispose();
    }
}
