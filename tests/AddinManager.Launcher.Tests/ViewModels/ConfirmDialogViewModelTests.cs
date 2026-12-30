using AddinManager.Launcher.ViewModels.Dialogs;
namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>
/// Кнопки окна подтверждения пишут результат (вид подхватывает его в DialogResult и
/// закрывается); подписи — из resx под текущую культуру.
/// </summary>
public sealed class ConfirmDialogViewModelTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void ChoiceCommand_SetsResult(bool confirm, bool expectedResult)
    {
        var model = new ConfirmDialogViewModel(TestLocalization.For<ConfirmDialogViewModel>());
        Assert.Null(model.Result);

        (confirm ? model.YesCommand : model.NoCommand).Execute(null);

        Assert.Equal(expectedResult, model.Result);
    }

    [Fact]
    public void Labels_FollowCurrentUiCulture()
    {
        var model = new ConfirmDialogViewModel(TestLocalization.For<ConfirmDialogViewModel>());

        TestCulture.RunIn("ru", () =>
        {
            Assert.Equal("Да", model.YesLabel);
            Assert.Equal("Нет", model.NoLabel);
        });
        TestCulture.RunIn("en", () =>
        {
            Assert.Equal("Yes", model.YesLabel);
            Assert.Equal("No", model.NoLabel);
        });
    }

    [Fact]
    public void Show_WithCustomLabels_OverridesButtonCaptions()
    {
        var model = new ConfirmDialogViewModel(TestLocalization.For<ConfirmDialogViewModel>());

        model.Show("Заменить файл?", "Заменить", "Отмена");

        Assert.Equal("Заменить файл?", model.Message);
        Assert.Equal("Заменить", model.YesLabel);
        Assert.Equal("Отмена", model.NoLabel);
    }
}
