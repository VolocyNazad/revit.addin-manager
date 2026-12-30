namespace Revit.AddinManager.Setup.ViewModels;

/// <summary>The page currently shown by the setup window.</summary>
public enum SetupStep
{
    /// <summary>The welcome page with the installation choices.</summary>
    Welcome,

    /// <summary>The progress page while msiexec runs.</summary>
    Installing,

    /// <summary>The success page.</summary>
    Finished,

    /// <summary>The failure page.</summary>
    Failed,
}
