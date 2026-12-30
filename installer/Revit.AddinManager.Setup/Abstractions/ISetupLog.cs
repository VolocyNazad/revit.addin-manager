namespace Revit.AddinManager.Setup.Abstractions;

/// <summary>Appends setup diagnostics to a log file.</summary>
public interface ISetupLog
{
    /// <summary>Gets the absolute path of the setup log file.</summary>
    string Path { get; }

    /// <summary>Writes one informational line.</summary>
    /// <param name="message">The text to write.</param>
    void Info(string message);

    /// <summary>Writes one error line.</summary>
    /// <param name="message">The text to write.</param>
    void Error(string message);
}
