using System.IO;
using AddinManager.Core.Abstractions.Manifests;
using AddinManager.Core.Abstractions.Parsing;
using AddinManager.Core.Manifests;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>
/// Часть плотного логирования и покрытия тестами "сервисов обновления данных аддинов": до этой
/// задачи <see cref="ManifestSettingsViewModel"/> не имел вообще никакого тестового покрытия.
/// Использует версию "2026" — единственную границу, где <see cref="RevitManifestSchema"/>
/// поддерживает <see cref="ManifestSettings"/> (см. её комментарий), иначе <c>IsSupported</c>
/// был бы false и <c>Save</c> — недоступен.
/// </summary>
public sealed class ManifestSettingsViewModelTests : IDisposable
{
    private readonly TempDirectorySet _tempDirectories = new();
    private readonly IAddinManifestParser _parser =
        new LinqToXmlAddinManifestParser(TestLocalization.For<LinqToXmlAddinManifestParser>());
    private readonly IManifestSchema _schema = new RevitManifestSchema();

    [Fact]
    public void Save_ValidChange_LogsInformationAndRefreshesList()
    {
        var (list, _) = NewListWithFile("2026");
        var logger = new RecordingLogger<ManifestSettingsViewModel>();
        var settings = new ManifestSettingsViewModel(
            list, _parser, NewMarkupService(), _schema, logger,
            new FakeLocalizationService(), TestLocalization.For<ManifestSettingsViewModel>(),
            new RecordingUiDispatcher(),
            new FakeRevitProcessGuard(),
            list);

        Assert.True(settings.IsSupported);
        settings.SetUseRevitContextCommand.Execute("True");
        Assert.True(settings.IsDirty);
        Assert.True(settings.SaveCommand.CanExecute(null));

        settings.SaveCommand.Execute(null);

        Assert.True(
            logger.HasEntry(LogLevel.Information, "сохранены"),
            "Успешное сохранение ManifestSettings должно быть залогировано на уровне Information.");
        Assert.True(list.Files.Single().File.Manifest.Settings?.UseRevitContext);
    }

    [Fact]
    public void UnsupportedVersion_CannotSave()
    {
        var (list, _) = NewListWithFile("2025");
        var logger = new RecordingLogger<ManifestSettingsViewModel>();
        var settings = new ManifestSettingsViewModel(
            list, _parser, NewMarkupService(), _schema, logger,
            new FakeLocalizationService(), TestLocalization.For<ManifestSettingsViewModel>(),
            new RecordingUiDispatcher(),
            new FakeRevitProcessGuard(),
            list);

        Assert.False(settings.IsSupported);
        Assert.False(settings.SaveCommand.CanExecute(null));
    }

    [Fact]
    public void RevertingToOriginalValue_ClearsDirty()
    {
        var (list, _) = NewListWithFile("2026");
        var settings = NewViewModel(list);
        settings.SetUseRevitContextCommand.Execute("True");
        Assert.True(settings.IsDirty);

        settings.SetUseRevitContextCommand.Execute("Unset");

        Assert.False(settings.IsDirty);
    }

    [Fact]
    public void WhitespaceOnlyContextName_IsNotAChange()
    {
        var (list, _) = NewListWithFile("2026");
        var settings = NewViewModel(list);

        settings.ContextName = "   ";

        Assert.False(settings.IsDirty);
    }

    [Fact]
    public void Save_ValidChange_ClearsDirty()
    {
        var (list, _) = NewListWithFile("2026");
        var settings = NewViewModel(list);
        settings.SetUseRevitContextCommand.Execute("True");

        settings.SaveCommand.Execute(null);

        Assert.False(settings.IsDirty);
        Assert.False(settings.SaveCommand.CanExecute(null));
    }

    private ManifestSettingsViewModel NewViewModel(ListViewModel list) =>
        new(
            list, _parser, NewMarkupService(), _schema, NullLogger<ManifestSettingsViewModel>.Instance,
            new FakeLocalizationService(), TestLocalization.For<ManifestSettingsViewModel>(),
            new RecordingUiDispatcher(), new FakeRevitProcessGuard(), list);

    private FileAddinMarkupService NewMarkupService() =>
        new(_parser, NullLogger<FileAddinMarkupService>.Instance, new FakeRevitProcessGuard(), TestLocalization.For<FileAddinMarkupService>());

    private (ListViewModel List, string Path) NewListWithFile(string version)
    {
        var userRoot = NewRoot();
        var versionDir = Path.Combine(userRoot, "Autodesk", "Revit", "Addins", version);
        Directory.CreateDirectory(versionDir);
        var path = Path.Combine(versionDir, "A.addin");
        File.WriteAllText(path, TestManifestXml.ValidAddin("Original"));

        var store = new FileSystemAddinStore(_parser, NullLogger<FileSystemAddinStore>.Instance, new FakeRevitProcessGuard(), TestLocalization.For<FileSystemAddinStore>(), userRoot, NewRoot());
        var list = ListViewModelFixture.Create(store);

        return (list, path);
    }

    private string NewRoot() => _tempDirectories.Create();

    /// <inheritdoc />
    public void Dispose()
    {
        _tempDirectories.Dispose();
    }
}
