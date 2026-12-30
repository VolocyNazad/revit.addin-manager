namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Добавляет диагностику установщика в файл журнала.</summary>
public interface ISetupLog
{
    /// <summary>Получает абсолютный путь к файлу журнала установщика.</summary>
    string Path { get; }

    /// <summary>Записывает одну информационную строку.</summary>
    /// <param name="message">Текст для записи.</param>
    void Info(string message);

    /// <summary>Записывает одну строку ошибки.</summary>
    /// <param name="message">Текст для записи.</param>
    void Error(string message);
}
