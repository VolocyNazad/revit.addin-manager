using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shell;
using System.Xml.Linq;
using AddinManager.Launcher.Behaviors;

namespace AddinManager.Launcher.Tests.Behaviors;

/// <summary>
/// Поведение масштаба главного окна: размеры WindowChrome и логический размер корня следуют
/// за процентом масштаба, а Ctrl + колесо передаёт направление шага привязанной команде.
/// </summary>
public sealed class WindowScaleBehaviorTests
{
    private static readonly XNamespace BehaviorsNamespace = "clr-namespace:AddinManager.Launcher.Behaviors";

    [Fact]
    public void SetScalePercent_UpdatesChromeAndRootLogicalSize()
    {
        RunOnSta(() =>
        {
            var root = new Grid();
            var window = new Window
            {
                Width = 1250,
                Height = 720,
                Content = root,
            };
            var chrome = new WindowChrome
            {
                CaptionHeight = 40,
                CornerRadius = new CornerRadius(8),
            };
            WindowChrome.SetWindowChrome(window, chrome);

            WindowScaleBehavior.SetScalePercent(window, 125);

            Assert.Equal(50, chrome.CaptionHeight, precision: 6);
            Assert.Equal(10, chrome.CornerRadius.TopLeft, precision: 6);
            Assert.Equal(1000, root.Width, precision: 6);
            Assert.Equal(576, root.Height, precision: 6);
        });
    }

    [Fact]
    public void TryStepScale_CtrlWheel_PassesDirectionToCommand()
    {
        RunOnSta(() =>
        {
            var command = new RecordingCommand();
            var window = new Window { Content = new Grid() };
            WindowScaleBehavior.SetScaleStepCommand(window, command);

            Assert.True(WindowScaleBehavior.TryStepScale(window, 120, ModifierKeys.Control));
            Assert.True(WindowScaleBehavior.TryStepScale(window, -120, ModifierKeys.Control));
            Assert.Equal([1, -1], command.Parameters);
            Assert.False(WindowScaleBehavior.TryStepScale(window, 120, ModifierKeys.None));
            Assert.False(WindowScaleBehavior.TryStepScale(window, 0, ModifierKeys.Control));
        });
    }

    [Fact]
    public void MainWindow_AttachesScaleBehaviorBindings()
    {
        var path = Path.Combine(RepositoryRoot.Find(), "src", "AddinManager.Launcher", "MainWindow.xaml");
        var root = XDocument.Load(path).Root!;

        Assert.Equal("{Binding AppScalePercent}", (string?)root.Attribute(BehaviorsNamespace + "WindowScaleBehavior.ScalePercent"));
        Assert.Equal("{Binding StepScaleByCommand}", (string?)root.Attribute(BehaviorsNamespace + "WindowScaleBehavior.ScaleStepCommand"));
    }

    private static void RunOnSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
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

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (failure is not null)
            throw new InvalidOperationException("Тест поведения WPF должен выполняться в STA-потоке.", failure);
    }

    private sealed class RecordingCommand : ICommand
    {
        private EventHandler? _canExecuteChanged;

        public List<int> Parameters { get; } = [];

        public event EventHandler? CanExecuteChanged
        {
            add => _canExecuteChanged += value;
            remove => _canExecuteChanged -= value;
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => Parameters.Add((int)parameter!);
    }
}
