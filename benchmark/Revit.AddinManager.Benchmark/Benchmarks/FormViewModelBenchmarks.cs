using AddinManager.Core.Manifests;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Composition;
using AddinManager.Launcher.ViewModels;
using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Logging.Abstractions;
using Revit.AddinManager.Benchmark.Support;

namespace Revit.AddinManager.Benchmark.Benchmarks;

/// <summary>Измеряет работу при каждом нажатии клавиши при редактировании записи в зоне формы.</summary>
public class FormViewModelBenchmarks
{
    private readonly string[] _descriptions = ["Edited description A", "Edited description B"];
    private FormViewModel _form = null!;
    private int _index;

    [GlobalSetup]
    public void Setup()
    {
        string xml = ManifestSamples.CreateCommandXml();
        var parser = new LinqToXmlAddinManifestParser(BenchmarkLocalization.For<LinqToXmlAddinManifestParser>());
        AddinManifest manifest = parser.Parse(xml);
        var store = new FakeAddinStore();
        AddinFile file = ListFixture.CreateFile("2025", "A.addin", AddinScope.User, enabled: true, manifest);
        store.SetFiles("2025", file);
        ListViewModel list = ListFixture.Create(store, ["2025"]);

        var entrySelection = new FakeEntrySelection
        {
            SelectedEntry = new AddinEntryRowViewModel(
                manifest.Entries[0],
                index: 1,
                BenchmarkLocalization.For<AddinEntryRowViewModel>(),
                duplicateInFile: false,
                duplicateAcrossFiles: false),
        };

        _form = new FormViewModel(
            entrySelection,
            list,
            list,
            parser,
            new FakeMarkupService(parser, xml),
            new RevitManifestSchema(),
            NullLogger<FormViewModel>.Instance,
            new FakeLocalizationService(),
            BenchmarkLocalization.For<FormViewModel>(),
            new SelectableOptionViewModelFactory(),
            new RecordingUiDispatcher(),
            new FakeRevitProcessGuard());
    }

    [Benchmark]
    public string EditDescription()
    {
        _form.Description = _descriptions[_index++ % _descriptions.Length];
        return _form.Description ?? string.Empty;
    }

    [Benchmark]
    public bool ToggleVisibilityChip()
    {
        SelectableOptionViewModel chip = _form.VisibilityModeOptions[0];
        chip.IsSelected = !chip.IsSelected;
        return chip.IsSelected;
    }
}
