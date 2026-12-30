using System.IO;

namespace AddinManager.Testing;

/// <summary>
/// Регистрирует временные каталоги, созданные тестом, и удаляет их при освобождении, чтобы каждый
/// тестовый проект убирал за собой одинаково. Общий доступ через связанные исходники в <c>tests/Shared</c>.
/// </summary>
public sealed class TempDirectorySet : IDisposable
{
    private readonly List<string> _roots = [];

    /// <summary>Создаёт уникальный путь временного каталога и регистрирует его для очистки.</summary>
    /// <returns>Путь к каталогу; вызывающий код создаёт каталог, когда он действительно нужен.</returns>
    public string Create()
    {
        string root = Path.Combine(Path.GetTempPath(), "AddinManagerTests-" + Guid.NewGuid());
        _roots.Add(root);
        return root;
    }

    /// <summary>Удаляет все зарегистрированные каталоги; каталог, который не удалось удалить, не считается провалом теста.</summary>
    public void Dispose()
    {
        foreach (string root in _roots)
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (IOException)
            {
                // Temporary test folder — not critical if it could not be removed.
            }
            catch (UnauthorizedAccessException)
            {
                // Temporary test folder — not critical if it could not be removed.
            }
        }

        _roots.Clear();
    }
}
