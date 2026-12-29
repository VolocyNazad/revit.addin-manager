using System.IO;
using System.Windows.Input;
using System.Xml.Linq;
using AddinManager.Launcher.Abstractions;
using AddinManager.Launcher.Behaviors;

namespace AddinManager.Launcher.Tests.Behaviors;

/// <summary>
/// Поведение встроенного переименования: Enter сохраняет, Esc отменяет, потеря фокуса
/// сохраняет только активное переименование, а XAML подключает поведение вместо обработчиков.
/// </summary>
public sealed class InlineRenameBehaviorTests
{
    private static readonly XNamespace BehaviorsNamespace = "clr-namespace:AddinManager.Launcher.Behaviors";

    [Theory]
    [InlineData(Key.Enter, true, 1, 0)]
    [InlineData(Key.Escape, true, 0, 1)]
    [InlineData(Key.A, false, 0, 0)]
    public void TryHandleKey_HandlesOnlyRenameKeys(Key key, bool expectedHandled, int expectedCommits, int expectedCancels)
    {
        var row = new TestRow();

        Assert.Equal(expectedHandled, InlineRenameBehavior.TryHandleKey(row, key));
        Assert.Equal(expectedCommits, row.CommitCount);
        Assert.Equal(expectedCancels, row.CancelCount);
    }

    [Fact]
    public void CommitIfRenaming_OnlyCommitsActiveRename()
    {
        var renaming = new TestRow { IsRenaming = true };
        var idle = new TestRow { IsRenaming = false };

        InlineRenameBehavior.CommitIfRenaming(renaming);
        InlineRenameBehavior.CommitIfRenaming(idle);

        Assert.Equal(1, renaming.CommitCount);
        Assert.Equal(0, idle.CommitCount);
    }

    [Fact]
    public void ListView_AttachesInlineRenameBehaviorToRenameBox()
    {
        var path = Path.Combine(RepositoryRoot.Find(), "src", "AddinManager.Launcher", "Views", "ListView.xaml");
        var renameBox = XDocument.Load(path)
            .Descendants()
            .Single(element => element.Name.LocalName == "TextBox" && (string?)element.Attribute(XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml") + "Name") == "RenameBox");

        Assert.Equal("True", (string?)renameBox.Attribute(BehaviorsNamespace + "InlineRenameBehavior.Enabled"));
        Assert.Null(renameBox.Attribute("KeyDown"));
        Assert.Null(renameBox.Attribute("LostKeyboardFocus"));
        Assert.Null(renameBox.Attribute("IsVisibleChanged"));
    }

    private sealed class TestRow : IInlineRenameRow
    {
        public bool IsRenaming { get; set; }

        public int CommitCount { get; private set; }

        public int CancelCount { get; private set; }

        public void CommitRename() => CommitCount++;

        public void CancelRename() => CancelCount++;
    }
}
