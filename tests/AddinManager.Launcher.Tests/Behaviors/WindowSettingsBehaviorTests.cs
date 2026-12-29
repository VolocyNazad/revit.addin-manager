using System.Windows;
using System.Windows.Threading;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.Behaviors;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Tests.Behaviors;

public sealed class WindowSettingsBehaviorTests
{
    [Fact]
    public void Attach_RestoresWidthHeightAndMaximizedState()
    {
        RunOnSta(() =>
        {
            var settings = new FakeWindowSettings
            {
                WindowWidth = 1100,
                WindowHeight = 700,
                IsWindowMaximized = true,
            };
            var window = NewWindow(800, 600);

            try
            {
                WindowSettingsBehavior.SetSettings(window, settings);

                Assert.Equal(1100, window.Width);
                Assert.Equal(700, window.Height);

                window.Show();
                DoEvents();

                Assert.Equal(WindowState.Maximized, window.WindowState);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void Closing_SavesCurrentBoundsAndNormalState()
    {
        RunOnSta(() =>
        {
            var settings = new FakeWindowSettings
            {
                WindowWidth = 760,
                WindowHeight = 520,
            };
            var window = NewWindow(760, 520);

            WindowSettingsBehavior.SetSettings(window, settings);
            window.Show();
            DoEvents();
            window.Close();
            DoEvents();

            Assert.InRange(settings.WindowWidth, 759, 761);
            Assert.InRange(settings.WindowHeight, 519, 521);
            Assert.False(settings.IsWindowMaximized);
        });
    }

    [Fact]
    public void ClosingMaximizedWindow_SavesRestoreBoundsAndMaximizedState()
    {
        RunOnSta(() =>
        {
            var settings = new FakeWindowSettings
            {
                WindowWidth = 720,
                WindowHeight = 500,
            };
            var window = NewWindow(720, 500);

            WindowSettingsBehavior.SetSettings(window, settings);
            window.Show();
            DoEvents();
            window.WindowState = WindowState.Maximized;
            DoEvents();
            window.Close();
            DoEvents();

            Assert.InRange(settings.WindowWidth, 719, 721);
            Assert.InRange(settings.WindowHeight, 499, 501);
            Assert.True(settings.IsWindowMaximized);
        });
    }

    [Fact]
    public void ReplacingSettings_DetachesPreviousState()
    {
        RunOnSta(() =>
        {
            var first = new FakeWindowSettings
            {
                WindowWidth = 900,
                WindowHeight = 600,
            };
            var second = new FakeWindowSettings
            {
                WindowWidth = 1000,
                WindowHeight = 650,
            };
            var window = NewWindow(800, 500);

            WindowSettingsBehavior.SetSettings(window, first);
            window.Show();
            DoEvents();
            WindowSettingsBehavior.SetSettings(window, second);
            window.Close();
            DoEvents();

            Assert.Equal(900, first.WindowWidth);
            Assert.Equal(600, first.WindowHeight);
            Assert.InRange(second.WindowWidth, 999, 1001);
            Assert.InRange(second.WindowHeight, 649, 651);
        });
    }

    private static Window NewWindow(double width, double height) => new()
    {
        Width = width,
        Height = height,
        ShowInTaskbar = false,
        ShowActivated = false,
        WindowStyle = WindowStyle.None,
        WindowStartupLocation = WindowStartupLocation.Manual,
        Left = 0,
        Top = 0,
    };

    private static void DoEvents()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(
            DispatcherPriority.ApplicationIdle,
            new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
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
            throw new InvalidOperationException("WPF dialog operations require an STA thread.", failure);
    }

    private sealed class FakeWindowSettings : IWindowSettings
    {
        public MainLayout MainLayout { get; set; } = MainLayout.Split;
        public EditorMode EditorMode { get; set; } = EditorMode.Form;
        public double ListFraction { get; set; } = 0.30;
        public double EntriesFraction { get; set; } = 0.35;
        public double WindowWidth { get; set; } = 1250;
        public double WindowHeight { get; set; } = 720;
        public bool IsWindowMaximized { get; set; }
    }
}
