using CommunityToolkit.Mvvm.ComponentModel;

namespace AddinManager.Launcher.ViewModels;

/// <summary>Одна строка в выборе цветовой схемы с образцом предпросмотра и состоянием выбора.</summary>
public sealed partial class ColorSchemeOptionViewModel : ObservableObject
{
    /// <summary>Создаёт строку выбора для одной цветовой схемы.</summary>
    /// <param name="id">Идентификатор схемы.</param>
    /// <param name="name">Локализованное отображаемое имя схемы.</param>
    /// <param name="previewBackground">Цвет фона плитки предпросмотра.</param>
    /// <param name="previewAccent">Цвет акцентной полосы предпросмотра.</param>
    /// <param name="isSelected">Выбрана ли эта схема в данный момент.</param>
    public ColorSchemeOptionViewModel(
        string id,
        string name,
        string previewBackground,
        string previewAccent,
        bool isSelected)
    {
        Id = id;
        _previewBackground = previewBackground;
        _previewAccent = previewAccent;
        _name = name;
        _isSelected = isSelected;
    }

    /// <summary>Возвращает идентификатор схемы.</summary>
    public string Id { get; }

    /// <summary>Возвращает или задаёт цвет фона плитки предпросмотра для текущего режима.</summary>
    [ObservableProperty]
    private string _previewBackground;

    /// <summary>Возвращает или задаёт цвет акцентной полосы предпросмотра для текущего режима.</summary>
    [ObservableProperty]
    private string _previewAccent;

    /// <summary>Возвращает или задаёт локализованное отображаемое имя схемы.</summary>
    [ObservableProperty]
    private string _name;

    /// <summary>Возвращает или задаёт, выбрана ли эта схема в данный момент.</summary>
    [ObservableProperty]
    private bool _isSelected;
}
