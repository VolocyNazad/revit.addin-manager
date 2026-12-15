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

    [Fact]
    public void TryHandleKey_Enter_CommitsRename()
    {
        var row = new TestRow();

        Assert.True(InlineRenameBehavior.TryHandleKey(row, Key.Enter));
        Assert.Equal(1, row.CommitCount);
        Assert.Equal(0, row.CancelCount);
    }

    [Fact]
    public void TryHandleKey_Escape_CancelsRename()
    {
        var row = new TestRow();

        Assert.True(InlineRenameBehavior.TryHandleKey(row, Key.Escape));
        Assert.Equal(0, row.CommitCount);
        Assert.Equal(1, row.CancelCount);
    }

    [Fact]
    public void TryHandleKey_OtherKey_IsIgnored()
    {
        var row = new TestRow();

        Assert.False(InlineRenameBehavior.TryHandleKey(row, Key.A));
        Assert.Equal(0, row.CommitCount);
        Assert.Equal(0, row.CancelCount);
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
