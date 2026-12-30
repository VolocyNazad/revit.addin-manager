using AddinManager.Core.Abstractions;
using System.Globalization;
using System.IO;
using System.Reflection;
using Revit.AddinManager.Setup.Abstractions;
using Revit.AddinManager.Setup.Localization;
using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Services;

/// <summary>Извлекает MSI-пакет, встроенный в исполняемый файл установщика, или использует явный путь.</summary>
public sealed class MsiPayloadProvider : IMsiPayloadProvider
{
    private const string EmbeddedMsiResourceName = "Revit.AddinManager.Setup.Resources.RevitAddinManager.msi";

    /// <inheritdoc />
    public async Task<MsiPayload> AcquireAsync(string? explicitMsiPath, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(explicitMsiPath))
        {
            string path = Path.GetFullPath(explicitMsiPath);
            if (!File.Exists(path))
                throw new FileNotFoundException(
                    string.Format(CultureInfo.InvariantCulture, SetupStrings.Get("MsiFileNotFoundFormat"), path),
                    path);

            return new MsiPayload(path, temporaryDirectory: null);
        }

        Stream? resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(EmbeddedMsiResourceName);
        if (resource is null)
            throw new InvalidOperationException(SetupStrings.Get("MissingPayloadError"));

        await using (resource)
        {
            string temporaryDirectory = Path.Combine(
                Path.GetTempPath(),
                $"{ProductIdentity.ProductName}-setup-{Guid.NewGuid():N}");
            Directory.CreateDirectory(temporaryDirectory);
            string msiPath = Path.Combine(temporaryDirectory, ProductIdentity.GetMsiAssetName(SetupInfo.Version));
            await using FileStream file = File.Create(msiPath);
            await resource.CopyToAsync(file, cancellationToken);
            return new MsiPayload(msiPath, temporaryDirectory);
        }
    }
}

