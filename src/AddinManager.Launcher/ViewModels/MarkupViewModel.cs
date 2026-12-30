using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Windows.Input;
using AddinManager.Core.Abstractions.Guard;
using AddinManager.Core.Abstractions.Storage;
using AddinManager.Core.Diagnostics;
using AddinManager.Core.Guard;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Localization.Abstractions;
using AddinManager.Scaling.Abstractions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace AddinManager.Launcher.ViewModels;

/// <summary>
/// Подпанель разметки: сырой XML выбранного в списке файла — просмотр, правка, валидация и
/// сохранение (план, раздел 6 — «Вкладка сырого XML показывает весь файл»).
/// </summary>
public sealed partial class MarkupViewModel : ObservableObject, ISavablePane
{
    private readonly IFileSelection _fileSelection;
    private readonly IEntrySelection _entrySelection;
    private readonly IAddinFileCatalog _fileCatalog;
    private readonly IAddinMarkupService _markupService;
    private readonly IEditorScaleService _editorScaleService;
    private readonly ILogger<MarkupViewModel> _logger;
    private readonly ILocalizationService _localizationService;
    private readonly IStringLocalizer<MarkupViewModel> _localizer;
    private readonly IUiDispatcher _dispatcher;
    private readonly IRevitProcessGuard _guard;
    private AddinFile? _boundFile;
    private string? _savedXml;
    private HashSet<Guid> _externalIds = [];
    private bool _loading;

    /// <inheritdoc />
    ICommand ISavablePane.SaveCommand => SaveCommand;

    /// <inheritdoc />
    ICommand ISavablePane.DiscardCommand => DiscardCommand;

    [ObservableProperty]
    private AddinFileRowViewModel? _selectedFile;

    [ObservableProperty]
    private string? _rawXml;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isDirty;

    /// <summary>Состояние поиска по тексту разметки (строка поиска над редактором).</summary>
    public MarkupSearchViewModel Search { get; }

    /// <summary>Базовый кегль редактора разметки при масштабе 100 %.</summary>
    public const double BaseEditorFontSize = 10;

    /// <summary>Масштаб редактора разметки в процентах; не зависит от масштаба интерфейса.</summary>
    public int EditorScalePercent
    {
        get => _editorScaleService.ScalePercent;
        set
        {
            _editorScaleService.SetScalePercent(value);
            OnPropertyChanged(nameof(EditorScalePercent));
            OnPropertyChanged(nameof(EditorFontSize));
            OnPropertyChanged(nameof(EditorScaleButtonLabel));
            OnPropertyChanged(nameof(EditorScaleTooltip));
        }
    }

    /// <summary>Кегль редактора: базовые 10 единиц, умноженные на масштаб редактора.</summary>
    public double EditorFontSize => BaseEditorFontSize * EditorScalePercent / 100.0;

    /// <summary>Подпись кнопки масштаба редактора: мнемоника размера и процент, например <c>Aa 100%</c>.</summary>
    public string EditorScaleButtonLabel => $"Aa {EditorScalePercent}%";

    /// <summary>Тултип кнопки масштаба редактора ("Масштаб редактора: ...").</summary>
    public string EditorScaleTooltip =>
        string.Format(_localizer["EditorScaleTooltip"], EditorScalePercent);

    /// <summary>
    /// Пресеты масштаба редактора: 100 % и шаги по 10 % вверх до 200 %, вниз до 80 % и
    /// нижняя граница 75 %. Тот же список обходят шаги колесом, поэтому каждое значение
    /// доступно и из меню, и колесом.
    /// </summary>
    public IReadOnlyList<ScaleOptionViewModel> EditorScaleOptions { get; } =
    [
        new(75),
        new(80),
        new(90),
        new(100),
        new(110),
        new(120),
        new(130),
        new(140),
        new(150),
        new(160),
        new(170),
        new(180),
        new(190),
        new(200),
    ];

    /// <summary>Revit запущен — редактор только для чтения, сохранение запрещено.</summary>
    [ObservableProperty]
    private bool _isLocked;

    /// <summary>
    /// Срез блока выбранной записи в <see cref="RawXml"/> для подсветки в редакторе.
    /// <see langword="null"/> — записи нет или её блока нет в текущем тексте.
    /// </summary>
    [ObservableProperty]
    private MarkupSpan? _selectedEntrySpan;

    /// <summary>
    /// Диагностические срезы в <see cref="RawXml"/> для подсветки в редакторе: пустые
    /// обязательные поля (<c>Assembly</c>/<c>AddInId</c>/<c>FullClassName</c>) и
    /// повторяющиеся значения <c>AddInId</c> — то же, что блокирует сохранение.
    /// </summary>
    [ObservableProperty]
    private IReadOnlyList<MarkupSpan> _diagnosticSpans = [];

    /// <summary>
    /// Создает подпанель и сразу загружает то, что уже выбрано в списке.
    /// </summary>
    /// <param name="fileSelection">
    /// Выбор файла — источник разметки. Прямая зависимость только на узкий контракт,
    /// а не на зону целиком (docs/architecture.md, раздел MVVM).
    /// </param>
    /// <param name="search">Состояние поиска по тексту разметки (строка поиска над редактором).</param>
    /// <param name="markupService">Чтение/валидация/сохранение сырого XML.</param>
    /// <param name="logger">Логгер подпанели.</param>
    /// <param name="localizationService">Сервис языка — смена языка перечитывает подписи через <see cref="RefreshSnapshot"/>.</param>
    /// <param name="localizer">Строки подпанели и её ошибок.</param>
    /// <param name="dispatcher">Маршалинг событий сторожа в поток UI.</param>
    /// <param name="guard">Сторож запущенного Revit — редактор гаснет, пока он жив.</param>
    /// <param name="entrySelection">
    /// Выбор записи — источник подсвечиваемого блока. Тот же узкий контракт,
    /// что уже есть у <see cref="FormViewModel"/>.
    /// </param>
    /// <param name="fileCatalog">Каталог файлов — обновление после сохранений и кросс-файловые дубли.</param>
    /// <param name="editorScaleService">Масштаб редактора разметки — отдельно от масштаба интерфейса.</param>
    public MarkupViewModel(
        IFileSelection fileSelection,
        MarkupSearchViewModel search,
        IAddinMarkupService markupService,
        ILogger<MarkupViewModel> logger,
        ILocalizationService localizationService,
        IStringLocalizer<MarkupViewModel> localizer,
        IUiDispatcher dispatcher,
        IRevitProcessGuard guard,
        IEntrySelection entrySelection,
        IAddinFileCatalog fileCatalog,
        IEditorScaleService editorScaleService)
    {
        _fileSelection = fileSelection;
        Search = search;
        _markupService = markupService;
        _logger = logger;
        _localizationService = localizationService;
        _localizer = localizer;
        _dispatcher = dispatcher;
        _guard = guard;
        _entrySelection = entrySelection;
        _fileCatalog = fileCatalog;
        _editorScaleService = editorScaleService;
        _fileSelection.PropertyChanged += OnFileSelectionChanged;
        _fileCatalog.Files.CollectionChanged += OnCatalogFilesChanged;
        _localizationService.LanguageChanged += (_, _) =>
        {
            RefreshSnapshot();
            Search.RefreshLocalizedText();
        };
        _guard.Changed += (_, _) => _dispatcher.Invoke(SyncEditLock);
        _entrySelection.PropertyChanged += OnEntrySelectionChanged;
        LoadFrom(_fileSelection.SelectedFile);
        SyncEditLock();
    }

    private void OnFileSelectionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(IFileSelection.SelectedFile) or null))
            return;

        var row = ((IFileSelection)sender!).SelectedFile;

        // Тот же файл: уведомление пришло от восстановления подсветки строки в списке, а не от
        // смены выбора — перечитывать текст и терять несохранённые правки незачем.
        if (ReferenceEquals(row, SelectedFile))
            return;

        LoadFrom(row);
    }

    private void OnEntrySelectionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(IEntrySelection.SelectedEntry) or null)
            UpdateSelectedEntrySpan();
    }

    private void LoadFrom(AddinFileRowViewModel? row)
    {
        if (IsDirty && row != SelectedFile)
        {
            _logger.LogWarning(
                "Переключение с {From} на {To} с несохранёнными изменениями — правки отброшены",
                SelectedFile?.FileName ?? "-", row?.FileName ?? "-");
        }

        SelectedFile = row;
        _boundFile = row?.File;
        RefreshExternalIds();
        SyncEditLock();

        _loading = true;
        try
        {
            ErrorMessage = null;
            RawXml = _boundFile is { } file ? _markupService.ReadRaw(file) : null;
            _savedXml = RawXml;
            IsDirty = false;
            UpdateSelectedEntrySpan();
            UpdateDiagnosticSpans();
        }
        catch (IOException ex)
        {
            RawXml = null;
            _savedXml = null;
            ErrorMessage = _localizer["MarkupError_ReadFailed", ex.Message];
            UpdateSelectedEntrySpan();
            UpdateDiagnosticSpans();
            _logger.LogError(ex, "Не удалось прочитать {FileName}", row?.FileName);
        }
        finally
        {
            _loading = false;
        }
    }

    partial void OnRawXmlChanged(string? value)
    {
        // Поиск пересчитывается и при программной подстановке текста (смена файла/Discard):
        // совпадения должны описывать тот текст, который сейчас в редакторе.
        Search.SetDocumentText(value);

        if (_loading)
            return;

        // Срез НЕ пересчитываем: иначе каждое нажатие клавиши заново выделяло бы блок и
        // уводило каретку в его начало. Свежий срез посчитается при следующей смене выбора.
        // Диагностику, наоборот, пересчитываем на каждое нажатие: маркеры не трогают
        // выделение и каретку, а пустые поля и дубли должны подсвечиваться сразу при вводе.
        IsDirty = value != _savedXml;
        ErrorMessage = value is null ? null : _markupService.Validate(value);
        UpdateDiagnosticSpans();
    }

    /// <summary>Выбрать масштаб редактора разметки.</summary>
    /// <param name="percent">Новый масштаб в процентах.</param>
    [RelayCommand]
    public void SetEditorScale(int percent) => EditorScalePercent = percent;

    /// <summary>Изменить масштаб редактора на шаг по направлению из колеса мыши.</summary>
    /// <param name="direction">Направление шага: положительное — увеличить, отрицательное — уменьшить.</param>
    [RelayCommand]
    private void StepEditorScaleBy(int direction) => StepEditorScale(direction);

    /// <summary>
    /// Изменить масштаб редактора на соседний пресет вверх или вниз. Шаг идёт по
    /// <see cref="EditorScaleOptions"/>, поэтому колесо и меню всегда дают одни и те же значения.
    /// </summary>
    /// <param name="direction">Направление: положительное — увеличить, отрицательное — уменьшить.</param>
    /// <returns><see langword="true"/>, если масштаб изменился; на границе диапазона — <see langword="false"/>.</returns>
    public bool StepEditorScale(int direction)
    {
        if (direction == 0)
            return false;

        int next = direction > 0
            ? EditorScaleOptions.Select(option => option.Percent).FirstOrDefault(percent => percent > EditorScalePercent, int.MinValue)
            : EditorScaleOptions.Select(option => option.Percent).LastOrDefault(percent => percent < EditorScalePercent, int.MinValue);
        if (next == int.MinValue)
            return false;

        EditorScalePercent = next;
        return true;
    }

    /// <summary>Можно сохранить: файл выбран, есть несохранённые изменения, текст валиден, Revit закрыт.</summary>
    private bool CanSave() => _boundFile is not null && IsDirty && ErrorMessage is null && !IsLocked;

    /// <summary>
    /// Сохраняет отредактированный XML (атомарно, с <c>.bak</c> — см. <see cref="IAddinMarkupService.Save"/>),
    /// затем перечитывает диск через <see cref="IAddinFileCatalog.Refresh"/> — тот же путь
    /// «диск — источник истины», что и у <see cref="FormViewModel.Save"/>: без этого список, панель записей
    /// и форма продолжали бы показывать манифест, прочитанный до правки в разметке, пока кто-то
    /// не нажмёт "Обновить" вручную.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (_boundFile is not { } file || RawXml is not { } xml)
            return;

        try
        {
            _markupService.Save(file, xml);
            _savedXml = xml;
            IsDirty = false;
            _logger.LogInformation(
                "Save: файл {FileName} сохранён из разметки, {Length} симв.", file.FileName, xml.Length);
            _fileCatalog.Refresh();
        }
        catch (Exception ex) when (ex is AddinManifestFormatException or IOException or RevitRunningException)
        {
            // Не логируем здесь повторно — IAddinMarkupService.Save уже залогировал причину
            // (LogWarning на отклонённой валидации, LogError на сбое записи) в момент, когда
            // она стала известна; здесь только реакция UI (см. тот же принцип у FormViewModel.Save).
            ErrorMessage = ex.Message;
        }
    }

    /// <summary>Можно отменить: есть несохранённые изменения и Revit закрыт.</summary>
    private bool CanDiscard() => IsDirty && !IsLocked;

    /// <summary>Возвращает последний сохранённый текст, отбрасывая правки.</summary>
    [RelayCommand(CanExecute = nameof(CanDiscard))]
    private void Discard()
    {
        _loading = true;
        try
        {
            RawXml = _savedXml;
            ErrorMessage = null;
            IsDirty = false;
        }
        finally
        {
            _loading = false;
        }

        UpdateDiagnosticSpans();
    }

    partial void OnIsDirtyChanged(bool value)
    {
        SaveCommand.NotifyCanExecuteChanged();
        DiscardCommand.NotifyCanExecuteChanged();
        RefreshSnapshot();
    }

    partial void OnIsLockedChanged(bool value)
    {
        SaveCommand.NotifyCanExecuteChanged();
        DiscardCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Разносит <see cref="IRevitProcessGuard.IsRunning"/> и недоступность файла по правам на себя.</summary>
    private void SyncEditLock() =>
        IsLocked = _guard.IsRunning || SelectedFile?.IsReadOnly == true;

    /// <summary>
    /// Пересчитывает <see cref="SelectedEntrySpan"/> по текущей записи и тексту. Вызывается
    /// только при смене выбора/файла — не при правке текста, иначе каждое нажатие клавиши
    /// заново выделяло бы блок и уводило каретку.
    /// </summary>
    private void UpdateSelectedEntrySpan()
    {
        SelectedEntrySpan = RawXml is { } xml && _entrySelection.SelectedEntry?.Entry.AddInId is { } id
            ? MarkupDiagnostics.FindEntrySpan(xml, id)
            : null;
    }

    /// <summary>
    /// Пересчитывает <see cref="DiagnosticSpans"/> по текущему тексту плюс идентификаторам
    /// других файлов той же версии: повтор <c>AddInId</c> подсвечивается, даже если второе
    /// вхождение лежит в другом файле (внутрифайловые дубли — как раньше, кросс-файловые —
    /// новое). Внешнее множество собирается здесь же, чтобы правка текста не требовала
    /// отдельного уведомления от списка.
    /// </summary>
    private void OnCatalogFilesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshExternalIds();
        UpdateDiagnosticSpans();
    }

    private void UpdateDiagnosticSpans() =>
        DiagnosticSpans = MarkupDiagnostics.FindDiagnosticSpans(RawXml, _externalIds);

    /// <summary>
    /// Идентификаторы других файлов той же версии, что выбранный. Пересчитываются при смене
    /// выбранного файла или состава каталога, а не на каждое изменение текста разметки.
    /// Дубли считаются только внутри версии: Revit грузит версии независимо.
    /// </summary>
    private void RefreshExternalIds()
    {
        _externalIds = _boundFile is { } bound
            ? AddinFileDuplicates.FindInOtherFiles(bound, _fileCatalog.Files.Select(row => row.File))
            : [];
    }

    partial void OnErrorMessageChanged(string? value) => SaveCommand.NotifyCanExecuteChanged();

    partial void OnSelectedFileChanged(AddinFileRowViewModel? value) => RefreshSnapshot();

    private void RefreshSnapshot() => OnPropertyChanged((string?)null);

    /// <summary>Приглашение выбрать файл, когда ничего не выбрано.</summary>
    public string EmptySelectionPrompt => _localizer["EmptySelection_FilePrompt"];

    /// <summary>Кнопка "Отменить" (хоткей: Esc в пределах панели).</summary>
    public string DiscardButtonLabel => $"{_localizer["DiscardButton"]} (Esc)";

    /// <summary>Кнопка "Сохранить" (хоткей: Ctrl+S).</summary>
    public string SaveButtonLabel => $"{_localizer["SaveButton"]} (Ctrl+S)";

    /// <inheritdoc />
    public override string ToString() =>
        $"Markup(File={SelectedFile?.FileName ?? "-"}, Dirty={IsDirty}, Error={ErrorMessage is not null})";
}
