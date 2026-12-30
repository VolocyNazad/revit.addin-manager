using System.Reflection;

namespace Revit.AddinManager.Setup;

/// <summary>Читает идентификатор сборки установщика.</summary>
public static class SetupInfo
{
    /// <summary>Получает версию продукта сборки установщика, включая метку предварительного выпуска, если она есть.</summary>
    public static string Version { get; } = ReadVersion();

    private static string ReadVersion()
    {
        // SDK пишет SemVer в InformationalVersion и добавляет метаданные сборки через '+':
        // "1.10.0-preview.6+7c7573a...". Для окна Setup метку сохраняем, хэш отрезаем.
        // AssemblyName.Version числовая (1.10.0.0) и метку -preview.6 не содержит.
        string? informational = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(informational))
        {
            int metadata = informational.IndexOf('+');
            return metadata >= 0 ? informational[..metadata] : informational;
        }

        Version? version = Assembly.GetExecutingAssembly().GetName().Version;
        return version is null
            ? "0.0.0"
            : $"{version.Major}.{version.Minor}.{version.Build}";
    }
}
