using System.ComponentModel;
using System.Globalization;
using System.IO;
using AddinManager.Core.Abstractions.Guard;
using AddinManager.Core.Abstractions.Installations;
using AddinManager.Core.Abstractions.Parsing;
using AddinManager.Core.Parsing;
using AddinManager.Core.Abstractions.Storage;
using AddinManager.Core.Manifests;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.Services;
using AddinManager.Launcher.ViewModels;
using AddinManager.Localization;
using AddinManager.Localization.Abstractions;
using AddinManager.Scaling.Abstractions;

namespace Revit.AddinManager.Benchmark.Support;

internal sealed class FakeAddinStore : IAddinStore
{
    private readonly Dictionary<string, List<AddinFile>> _byVersion = [];

    public void SetFiles(string version, params AddinFile[] files) => _byVersion[version] = [.. files];

    public IReadOnlyList<AddinFile> ScanVersion(string version) =>
        _byVersion.TryGetValue(version, out List<AddinFile>? files) ? files : [];

    public AddinFile SetEnabled(AddinFile file, bool enabled) => file with { Enabled = enabled };

    public byte[] Delete(AddinFile file) => [];

    public void Restore(string fullPath, byte[] content)
    {
    }

    public AddinFile Rename(AddinFile file, string newFileName) =>
        file with
        {
            FileName = AddinFileNames.Normalize(newFileName),
            FullPath = Path.Combine(Path.GetDirectoryName(file.FullPath) ?? string.Empty, AddinFileNames.Normalize(newFileName)),
        };

    public string GetTargetPath(string fileName, string version, AddinScope scope, bool enabled) =>
        enabled ? $@"C:\fake\{version}\{fileName}" : $@"C:\fake\{version}\disabled\{fileName}";

    public bool TargetExists(string fileName, string version, AddinScope scope, bool enabled) =>
        _byVersion.Values.SelectMany(files => files)
            .Any(file => string.Equals(file.FullPath, GetTargetPath(fileName, version, scope, enabled), StringComparison.OrdinalIgnoreCase));

    public FileMoveResult Move(AddinFile file, string targetVersion, AddinScope targetScope, bool enabled, bool overwrite) =>
        new(file, null, null);

    public FileMoveResult Copy(AddinFile file, string targetVersion, AddinScope targetScope, bool enabled, bool overwrite) =>
        new(file, null, null);

    public AddinFile CreateFile(string fileName, string version, AddinScope scope, bool disabled)
    {
        string name = AddinFileNames.Normalize(fileName);
        string root = $@"C:\fake\{version}";
        var file = new AddinFile(
            name,
            scope,
            version,
            !disabled,
            disabled ? $@"{root}\disabled\{name}" : $@"{root}\{name}",
            root,
            new AddinManifest([], null, null, null, null, [], [], []));
        SetFiles(version, [.. ScanVersion(version), file]);
        return file;
    }
}

internal sealed class FakeRevitProcessGuard : IRevitProcessGuard
{
    private static readonly IReadOnlySet<string> NoVersions = new HashSet<string>(StringComparer.Ordinal);

    public bool IsRunning => false;

    public IReadOnlySet<string> RunningVersions => NoVersions;

    public event EventHandler? Changed
    {
        add { }
        remove { }
    }

    public void Start()
    {
    }

    public void CheckNow()
    {
    }

    public void Dispose()
    {
    }
}

internal sealed class FakeAddinChangeWatcher : IAddinChangeWatcher
{
    public event EventHandler? Changed
    {
        add { }
        remove { }
    }

    public void Start()
    {
    }

    public void Dispose()
    {
    }
}

internal sealed class FakeLocalizationService : ILocalizationService
{
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");

    public AppLanguage Language { get; private set; } = AppLanguage.System;

    public CultureInfo Culture => English;

    public event EventHandler? LanguageChanged
    {
        add { }
        remove { }
    }

    public void SetLanguage(AppLanguage language) => Language = language;

    public void ApplyCurrentCulture()
    {
    }
}

internal sealed class FakeInstalledRevitVersions(params string[] versions) : IInstalledRevitVersions
{
    public IReadOnlyList<string> GetVersions() => versions;
}

internal sealed class FakeDialogService : IDialogService
{
    public bool Confirm(string message) => false;

    public NewFileOptions? PromptNewFile() => null;

    public AddinEntryType? PromptNewEntry() => null;

    public MoveCopyOptions? PromptMoveCopy(MoveCopyRequest request) => null;

    public bool PromptUpdate(string message, string downloadUrl) => false;
}

internal sealed class FakeToastService : IToastService
{
    public event EventHandler<ToastRequestedEventArgs>? ToastRequested
    {
        add { }
        remove { }
    }

    public void Show(string message)
    {
    }
}

internal sealed class FakeFolderOpener : IFolderOpener
{
    public void Reveal(string fullPath)
    {
    }
}

internal sealed class FakeClipboardService : IClipboardService
{
    public bool TrySetText(string text) => true;
}

internal sealed class FakeUndoService : IUndoService
{
    public bool HasUndo => false;

    public event EventHandler? Changed
    {
        add { }
        remove { }
    }

    public void Record(UndoAction action)
    {
    }

    public AddinFileIdentity Undo(Func<AddinFileIdentity, AddinFile?> resolveCurrentFile) =>
        throw new NotSupportedException();
}

internal sealed class FakeFileOperations : IFileOperations
{
    public FileOperationOutcome AddFile() => FileOperationOutcome.None;

    public FileOperationOutcome DeleteRow(AddinFileRowViewModel row) => FileOperationOutcome.None;

    public FileOperationOutcome DeleteSelected(IReadOnlyList<AddinFileRowViewModel> rows) => FileOperationOutcome.None;

    public FileOperationOutcome MoveCopy(AddinFileRowViewModel row, MoveCopyKind kind) => FileOperationOutcome.None;
}

internal sealed class FakeListFilterSettingsStore : IListFilterSettingsStore
{
    public FileListQuery Load() => FileListQuery.Default;

    public void Save(FileListQuery query)
    {
    }
}

internal sealed class RecordingUiDispatcher : IUiDispatcher
{
    public void Invoke(Action action) => action();

    public void Post(Action action) => action();
}

internal sealed class FakeEntrySelection : IEntrySelection
{
    private AddinEntryRowViewModel? _selectedEntry;

    public AddinEntryRowViewModel? SelectedEntry
    {
        get => _selectedEntry;
        set
        {
            if (ReferenceEquals(_selectedEntry, value))
                return;

            _selectedEntry = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedEntry)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

internal sealed class FakeEditorScaleService : IEditorScaleService
{
    public int ScalePercent => 100;

    public double ScaleFactor => 1.0;

    public void SetScalePercent(int percent)
    {
    }
}

internal sealed class FakeMarkupService(IAddinManifestParser parser, string rawXml) : IAddinMarkupService
{
    public string RawXml { get; set; } = rawXml;

    public string ReadRaw(AddinFile file) => RawXml;

    public string? Validate(string xml)
    {
        try
        {
            parser.Parse(xml);
            return null;
        }
        catch (AddinManifestFormatException ex)
        {
            return ex.Message;
        }
    }

    public void Save(AddinFile file, string xml) => RawXml = xml;
}
