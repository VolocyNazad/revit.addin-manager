namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Закрывает запущенные экземпляры лаунчера перед заменой его файлов MSI-пакетом.</summary>
public interface IRunningApplicationCloser
{
    /// <summary>Просит запущенные экземпляры закрыться и завершает оставшиеся.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task CloseAsync(CancellationToken cancellationToken);
}
