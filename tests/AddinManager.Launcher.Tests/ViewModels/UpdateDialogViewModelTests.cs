using AddinManager.Launcher.ViewModels.Dialogs;
namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>Диалог обновления: кнопки закрывают окно результатом, по умолчанию — без результата.</summary>
public sealed class UpdateDialogViewModelTests
{
    [Fact]
    public void Initial_NoResultAndEmptyMessage()
    {
        var model = NewModel();

        Assert.Null(model.Result);
        Assert.Equal(string.Empty, model.Message);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void ChoiceCommand_SetsResult(bool download, bool expectedResult)
    {
        var model = NewModel();

        (download ? model.DownloadCommand : model.LaterCommand).Execute(null);

        Assert.Equal(expectedResult, model.Result);
    }

    private static UpdateDialogViewModel NewModel() =>
        new(TestLocalization.For<UpdateDialogViewModel>());
}
