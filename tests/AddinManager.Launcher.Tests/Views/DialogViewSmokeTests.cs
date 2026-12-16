using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AddinManager.Launcher.Views;
using AddinManager.Launcher.Views.Dialogs;

namespace AddinManager.Launcher.Tests.Views;

/// <summary>
/// Дымовая проверка XAML: реальные диалоги и <see cref="MarkupView"/> создаются поверх ресурсов
/// <see cref="App"/>. Компиляция XAML не ловит ошибки, которые WPF находит только при разборе BAML
/// (например, неразрешимый <c>Setter.Property</c> в общем стиле окна или отсутствующий
/// <c>StaticResource</c>).
/// </summary>
public sealed class DialogViewSmokeTests
{
    [Fact]
    public void DialogViews_CanBeConstructed_WithApplicationResources()
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var application = new App();
                application.InitializeComponent();

                var initialScale = Assert.IsType<ScaleTransform>(application.Resources["AppScaleTransform"]);
                Assert.True(initialScale.IsFrozen);

                ConfirmDialogView confirm = new();
                AddFileDialogView addFile = new();
                AddEntryDialogView addEntry = new();
                UpdateDialogView update = new();
                MoveCopyDialogView moveCopy = new();
                MarkupView markup = new();

                Assert.NotNull(markup.FindName("EditorScaleButton"));
                Assert.NotNull(markup.FindName("Editor"));

                Border[] roots =
                [
                    Assert.IsType<Border>(confirm.Content),
                    Assert.IsType<Border>(addFile.Content),
                    Assert.IsType<Border>(addEntry.Content),
                    Assert.IsType<Border>(update.Content),
                    Assert.IsType<Border>(moveCopy.Content),
                ];
                Assert.All(roots, root => Assert.Same(initialScale, root.LayoutTransform));

                var scaled = new ScaleTransform(1.5, 1.5);
                scaled.Freeze();
                application.Resources["AppScaleTransform"] = scaled;
                Assert.All(roots, root => Assert.Same(scaled, root.LayoutTransform));
            }
            catch (System.Windows.Markup.XamlParseException exception)
            {
                failure = new InvalidOperationException(
                    $"{exception.BaseUri} line {exception.LineNumber}:{exception.LinePosition}: {exception.Message}",
                    exception);
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        Assert.Null(failure);
    }
}
