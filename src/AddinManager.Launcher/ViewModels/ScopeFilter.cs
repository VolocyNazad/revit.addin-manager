using AddinManager.Core.Storage;

namespace AddinManager.Launcher.ViewModels;

/// <summary>Фильтр списка по scope — поверх <see cref="AddinScope"/>.</summary>
public enum ScopeFilter
{
    /// <summary>Без фильтра.</summary>
    All,

    /// <summary>Только <see cref="AddinScope.User"/>.</summary>
    User,

    /// <summary>Только <see cref="AddinScope.Machine"/>.</summary>
    Machine,
}
