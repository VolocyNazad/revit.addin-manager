using System.Windows;
using AddinManager.Core.Manifests;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.ViewModels.Dialogs;
using AddinManager.Launcher.Views.Dialogs;

namespace AddinManager.Launcher.Services;

/// <summary>Вопросы через собственное окно вместо системного <c>MessageBox</c> (вызывать из потока UI).</summary>
public sealed class WpfDialogService(
    Func<ConfirmDialogView> confirmViewFactory,
    Func<AddFileDialogView> addFileViewFactory,
    Func<AddEntryDialogView> addEntryViewFactory,
    Func<UpdateDialogView> updateViewFactory,
    Func<MoveCopyDialogView> moveCopyViewFactory) : IDialogService
{
    /// <inheritdoc />
    public bool Confirm(string message) => ShowConfirm(message);

    /// <inheritdoc />
    public bool Confirm(string message, string yesLabel, string noLabel) =>
        ShowConfirm(message, yesLabel, noLabel);

    /// <inheritdoc />
    public NewFileOptions? PromptNewFile()
    {
        var view = addFileViewFactory();
        var model = (AddFileDialogViewModel)view.DataContext;
        view.Owner = Application.Current?.MainWindow;
        if (view.ShowDialog() != true)
            return null;

        return new NewFileOptions(model.FileName.Trim(), model.Scope, model.Version, model.IsDisabled);
    }

    /// <inheritdoc />
    public AddinEntryType? PromptNewEntry()
    {
        var view = addEntryViewFactory();
        var model = (AddEntryDialogViewModel)view.DataContext;
        view.Owner = Application.Current?.MainWindow;
        if (view.ShowDialog() != true)
            return null;

        return model.EntryType;
    }

    /// <inheritdoc />
    public MoveCopyOptions? PromptMoveCopy(MoveCopyRequest request)
    {
        var view = moveCopyViewFactory();
        var model = (MoveCopyDialogViewModel)view.DataContext;
        model.Initialize(request);
        view.Owner = Application.Current?.MainWindow;
        if (view.ShowDialog() != true)
            return null;

        return new MoveCopyOptions(model.Version, model.Scope, model.EnableAfter);
    }

    /// <inheritdoc />
    public bool PromptUpdate(string message)
    {
        var view = updateViewFactory();
        var model = (UpdateDialogViewModel)view.DataContext;
        model.Message = message;
        view.Owner = Application.Current?.MainWindow;
        return view.ShowDialog() == true;
    }

    private bool ShowConfirm(string message, string? yesLabel = null, string? noLabel = null)
    {
        var view = confirmViewFactory();
        var model = (ConfirmDialogViewModel)view.DataContext;
        model.Show(message, yesLabel, noLabel);
        view.Owner = Application.Current?.MainWindow;
        return view.ShowDialog() == true;
    }
}
