namespace Revit.AddinManager.Setup.ViewModels;

/// <summary>Страница, отображаемая в данный момент в окне установщика.</summary>
public enum SetupStep
{
    /// <summary>Страница приветствия с параметрами установки.</summary>
    Welcome,

    /// <summary>Страница выполнения во время работы msiexec.</summary>
    Installing,

    /// <summary>Страница успешного завершения.</summary>
    Finished,

    /// <summary>Страница ошибки.</summary>
    Failed,
}
