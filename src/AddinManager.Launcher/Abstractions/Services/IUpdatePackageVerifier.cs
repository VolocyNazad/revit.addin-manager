namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Проверяет, что скачанный установочный файл имеет доверенную подпись Authenticode.</summary>
public interface IUpdatePackageVerifier
{
    /// <summary>Возвращает, имеет ли файл действительную подпись Authenticode.</summary>
    /// <param name="filePath">Путь к проверяемому исполняемому файлу.</param>
    /// <returns><see langword="true"/>, если подпись доверенная.</returns>
    bool Verify(string filePath);
}
