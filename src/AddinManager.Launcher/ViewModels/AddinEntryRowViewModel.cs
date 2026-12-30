using System.ComponentModel;
using AddinManager.Core.Manifests;
using AddinManager.Launcher.Abstractions;
using Microsoft.Extensions.Localization;

namespace AddinManager.Launcher.ViewModels;

/// <summary>
/// Строка подпанели записей: один <see cref="AddinEntry"/> внутри файла, выбранного в зоне
/// списка (план, раздел 6 — Type-бейдж, отображаемое имя). Записи здесь не
/// редактируются и не имеют тоглов (план, раздел 2: «у записей нет переключателей»); структурное
/// редактирование выбранной записи — отдельная зона (<see cref="FormViewModel"/>), которая
/// читает эту строку через <c>EntriesViewModel.SelectedEntry</c>.
/// Не <c>ObservableObject</c>: <see cref="AddinEntry"/> — неизменяемая запись, и после
/// построения строки её отображаемые свойства никогда не меняются; единственное
/// изменяемое состояние — пакетный выбор <see cref="IsSelected"/> с ручным уведомлением.
/// </summary>
/// <param name="entry">Исходная запись манифеста.</param>
/// <param name="index">
/// Порядковый номер записи в файле, считая с 1 — используется только как запасное имя,
/// когда у записи нет ни <see cref="AddinEntry.Name"/>, ни <see cref="AddinEntry.Text"/>.
/// </param>
/// <param name="localizer">Строка запасного имени.</param>
/// <param name="duplicateInFile">
/// <c>AddInId</c> записи повторяется в других записях того же файла.
/// </param>
/// <param name="duplicateAcrossFiles">
/// <c>AddInId</c> записи встречается в других файлах той же версии Revit.
/// </param>
public sealed class AddinEntryRowViewModel(
    AddinEntry entry,
    int index,
    IStringLocalizer<AddinEntryRowViewModel> localizer,
    bool duplicateInFile = false,
    bool duplicateAcrossFiles = false) : INotifyPropertyChanged, IBulkSelectableRow
{
    private readonly string _addInIdText = entry.AddInId.ToString();
    private readonly string? _vendorSubtitle = BuildVendorSubtitle(entry.VendorId, entry.VendorDescription);
    private readonly string? _visibilityModesText = entry.VisibilityModes.Count > 0 ? string.Join(", ", entry.VisibilityModes) : null;
    private readonly string? _disciplinesText = entry.Disciplines.Count > 0 ? string.Join(", ", entry.Disciplines) : null;
    private readonly EntryWarningState _warnings = CollectWarnings(entry, duplicateInFile, duplicateAcrossFiles);
    private bool _isSelected;

    /// <summary>Исходная запись.</summary>
    public AddinEntry Entry { get; } = entry;

    /// <summary>
    /// Пакетный выбор строки (чекбокс слева, массовое удаление в <see cref="EntriesViewModel"/>).
    /// Единственное изменяемое состояние строки — остальное неизменно после построения,
    /// поэтому здесь ручной <see cref="INotifyPropertyChanged"/>, а не
    /// <c>ObservableObject</c>: генератору там нечего генерировать.
    /// </summary>
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
                return;
            _isSelected = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
        }
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Type записи (план, раздел 6 — бейдж <c>Application/DBApplication/Command</c>).</summary>
    public AddinEntryType Type => Entry.Type;

    /// <summary>Отображаемое имя: <c>Name ?? Text</c> (план, раздел 6), иначе — порядковый номер.</summary>
    public string DisplayName => Entry.Name ?? Entry.Text ?? localizer["EntryFallbackName", index];

    /// <summary>Карточка-тултип: подпись "Тип". Имена тегов (AddInId, Assembly, ...) — технические токены, не переводятся.</summary>
    public string TypeLabel => localizer["EntryTooltip_TypeLabel"];

    /// <summary>Карточка-тултип: подпись "Сборка".</summary>
    public string AssemblyLabel => localizer["EntryTooltip_AssemblyLabel"];

    /// <summary>Карточка-тултип: подпись "Класс".</summary>
    public string ClassLabel => localizer["EntryTooltip_ClassLabel"];

    /// <summary>Карточка-тултип: подпись "Вендор".</summary>
    public string VendorLabel => localizer["EntryTooltip_VendorLabel"];

    /// <summary>Карточка-тултип: подпись "Описание".</summary>
    public string DescriptionLabel => localizer["EntryTooltip_DescriptionLabel"];

    /// <summary>Подзаголовок "Vendor • VendorDescription", если задан хотя бы один.</summary>
    public string? VendorSubtitle => _vendorSubtitle;

    /// <summary>Уникальный идентификатор записи, приглушённым моноширинным текстом в строке.</summary>
    public string AddInIdText => _addInIdText;

    /// <summary>Значения VisibilityMode через запятую — <see langword="null"/>, если ни одного не задано (для карточки-тултипа).</summary>
    public string? VisibilityModesText => _visibilityModesText;

    /// <summary>Значения Discipline через запятую — <see langword="null"/>, если ни одного не задано (для карточки-тултипа).</summary>
    public string? DisciplinesText => _disciplinesText;

    /// <summary>
    /// В записи есть проблемы (пустые обязательные поля, неизвестный тип, дубль
    /// <c>AddInId</c> внутри файла или в других файлах той же версии) — вид показывает
    /// иконку предупреждения с <see cref="WarningMessage"/> в тултипе.
    /// </summary>
    public bool HasWarning => _warnings != EntryWarningState.None;

    /// <summary>Заголовок карточки-тултипа иконки предупреждения.</summary>
    public string WarningTooltipTitle => localizer["WarningTooltipTitle"];

    /// <summary>Причины <see cref="HasWarning"/> человеческим языком; <c>null</c>, когда всё чисто.</summary>
    public string? WarningMessage
    {
        get
        {
            if (_warnings == EntryWarningState.None)
                return null;

            var reasons = new List<string>(capacity: 4);
            if ((_warnings & EntryWarningState.EmptyRequiredValue) != 0)
                reasons.Add(localizer["WarningEmptyFields"]);
            if ((_warnings & EntryWarningState.UnknownEntryType) != 0)
                reasons.Add(localizer["WarningUnknownType"]);
            if ((_warnings & EntryWarningState.DuplicateInFile) != 0)
                reasons.Add(localizer["WarningDuplicateInFile"]);
            if ((_warnings & EntryWarningState.DuplicateAcrossFiles) != 0)
                reasons.Add(localizer["WarningDuplicateAcrossFiles"]);

            return string.Join("; ", reasons);
        }
    }

    /// <inheritdoc />
    public override string ToString() => $"Entry({DisplayName}, {Type}, {AddInIdText})";

    private static EntryWarningState CollectWarnings(
        AddinEntry entry,
        bool duplicateInFile,
        bool duplicateAcrossFiles)
    {
        EntryWarningState flags = EntryWarningState.None;
        if (duplicateInFile)
            flags |= EntryWarningState.DuplicateInFile;
        if (duplicateAcrossFiles)
            flags |= EntryWarningState.DuplicateAcrossFiles;

        foreach (ManifestIssue issue in AddinManifestValidator.ValidateEntry(entry))
        {
            flags |= issue.Kind switch
            {
                ManifestIssueKind.EmptyRequiredValue => EntryWarningState.EmptyRequiredValue,
                ManifestIssueKind.UnknownEntryType => EntryWarningState.UnknownEntryType,
                _ => EntryWarningState.None,
            };
        }

        return flags;
    }

    private static string? BuildVendorSubtitle(string? vendorId, string? vendorDescription)
    {
        bool hasId = !string.IsNullOrWhiteSpace(vendorId);
        bool hasDescription = !string.IsNullOrWhiteSpace(vendorDescription);
        if (hasId && hasDescription)
            return string.Concat(vendorId, " • ", vendorDescription);
        if (hasId)
            return vendorId;
        return hasDescription ? vendorDescription : null;
    }

    [Flags]
    private enum EntryWarningState
    {
        None = 0,
        EmptyRequiredValue = 1,
        UnknownEntryType = 2,
        DuplicateInFile = 4,
        DuplicateAcrossFiles = 8,
    }
}
