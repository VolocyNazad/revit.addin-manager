namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Verifies that a downloaded setup executable carries a trusted Authenticode signature.</summary>
public interface IUpdatePackageVerifier
{
    /// <summary>Returns whether the file has a valid Authenticode signature.</summary>
    /// <param name="filePath">The executable path to verify.</param>
    /// <returns><see langword="true"/> when the signature is trusted.</returns>
    bool Verify(string filePath);
}
