namespace AddinManager.Fonts.Abstractions;

/// <summary>Хранит семейства шрифтов, используемые интерфейсом и блоками кода.</summary>
public interface IFontSettingsService
{
    /// <summary>Возвращает имя семейства шрифта интерфейса.</summary>
    string InterfaceFont { get; }

    /// <summary>Возвращает имя семейства шрифта кода.</summary>
    string CodeFont { get; }

    /// <summary>Задаёт и сохраняет семейство шрифта интерфейса.</summary>
    /// <param name="fontFamily">Имя семейства шрифтов.</param>
    void SetInterfaceFont(string fontFamily);

    /// <summary>Задаёт и сохраняет семейство шрифта кода.</summary>
    /// <param name="fontFamily">Имя семейства шрифтов.</param>
    void SetCodeFont(string fontFamily);
}
