using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Linq;
using AddinManager.Launcher.Behaviors;
using ICSharpCode.AvalonEdit;

namespace AddinManager.Launcher.Tests.Behaviors;

/// <summary>
/// Ctrl + колесо над редактором разметки шагает масштаб самого редактора, окно такой
/// источник пропускает, а разметка вида связывает кегль и команду шага.
/// </summary>
public sealed class EditorScaleBehaviorTests
{
    private static readonly XNamespace BehaviorsNamespace = "clr-namespace:AddinManager.Launcher.Behaviors";
    private static readonly XNamespace AvalonEditNamespace = "http://icsharpcode.net/sharpdevelop/avalonedit";
    private static readonly XNamespace PresentationNamespace = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";

    [Fact]
    public void TryStepEditorScale_CtrlWheel_PassesDirectionToCommand()
    {
        RunOnSta(() =>
        {
            var editor = new TextEditor();
            var command = new RecordingCommand();
            AvalonEditMarkupBehavior.SetEditorScaleStepCommand(editor, command);

            Assert.True(AvalonEditMarkupBehavior.TryStepEditorScale(editor, 120, ModifierKeys.Control));
            Assert.True(AvalonEditMarkupBehavior.TryStepEditorScale(editor, -120, ModifierKeys.Control));
            Assert.Equal([1, -1], command.Parameters);
            Assert.False(AvalonEditMarkupBehavior.TryStepEditorScale(editor, 120, ModifierKeys.None));
            Assert.False(AvalonEditMarkupBehavior.TryStepEditorScale(editor, 0, ModifierKeys.Control));
        });
    }

    [Fact]
    public void IsInsideTextEditor_DetectsEditorSourceOnly()
    {
        RunOnSta(() =>
        {
            var editor = new TextEditor();
            var border = new Border();

            Assert.True(WindowScaleBehavior.IsInsideTextEditor(editor));
            Assert.False(WindowScaleBehavior.IsInsideTextEditor(border));
            Assert.False(WindowScaleBehavior.IsInsideTextEditor(null));
        });
    }

    [Fact]
    public void MarkupView_BindsEditorScaleAndFontSize()
    {
        var path = Path.Combine(RepositoryRoot.Find(), "src", "AddinManager.Launcher", "Views", "MarkupView.xaml");
        var root = XDocument.Load(path).Root!;
        var editor = root.Descendants(AvalonEditNamespace + "TextEditor").Single();

        Assert.Equal("{Binding EditorFontSize}", (string?)editor.Attribute("FontSize"));
        Assert.Equal(
            "{Binding StepEditorScaleByCommand}",
            (string?)editor.Attribute(BehaviorsNamespace + "AvalonEditMarkupBehavior.EditorScaleStepCommand"));

        var scaleButton = root.Descendants(PresentationNamespace + "Button")
            .Single(element => (string?)element.Attribute(XName.Get("Name", "http://schemas.microsoft.com/winfx/2006/xaml")) == "EditorScaleButton");
        Assert.Equal("{Binding EditorScaleButtonLabel}", (string?)scaleButton.Attribute("Content"));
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
