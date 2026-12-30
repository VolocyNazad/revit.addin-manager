using System.Security.Cryptography;
using System.Text;
using AddinManager.Core.Abstractions;
using WixSharp;
using File = System.IO.File;

// Stable product family id: never change, otherwise MajorUpgrade stops replacing old installs.
const string UpgradeCode = "e71ca8ca-d5e5-4a8a-a692-06a1fb708156";

if (args.Length != 3)
{
    Console.Error.WriteLine(
        $"Usage: {ProductIdentity.InstallerExecutableName} <product-version> <source-directory> <output-directory>");
    return 1;
}

// GitVersion отдаёт SemVer: стабильную 1.10.0 или превью 1.10.0-preview.6. MSI ProductVersion
// умеет только числовую major.minor.patch (Windows Installer не хранит -preview), поэтому:
//   - в Version (ProductVersion) идёт числовая часть 1.10.0;
//   - в имени файла и ProductCode участвует полная версия, чтобы preview.5 и preview.6
//     были разными продуктами и корректно заменяли друг друга.
string fullVersion = args[0].Trim();
if (!TryParseNumericVersion(fullVersion, out Version? version))
{
    Console.Error.WriteLine($"Invalid product version: '{args[0]}'. Expected format: major.minor.patch[-label].");
    return 1;
}

string sourceDirectory = Path.GetFullPath(args[1]);
string outputDirectory = Path.GetFullPath(args[2]);

if (!Directory.Exists(sourceDirectory))
{
    Console.Error.WriteLine($"Source directory does not exist: '{sourceDirectory}'.");
    return 1;
}

Directory.CreateDirectory(outputDirectory);

string productGuid = GenerateProductGuid(ProductIdentity.ProductName, fullVersion);

// В Program Files ставим только рантайм: символы отладки и XML-документация не нужны
// пользователю и раздувают установку. Собираем отфильтрованную копию во временной папке,
// чтобы не зависеть от того, как именно был собран источник.
string stagingDirectory = Path.Combine(Path.GetTempPath(), $"{ProductIdentity.ProductName}-install-{Guid.NewGuid():N}");
try
{
    CopyRuntimeFiles(sourceDirectory, stagingDirectory);

    Project project = new()
    {
        // Превью-сборки одной SemVer-версии (1.10.0-preview.5 и 1.10.0-preview.6) имеют одинаковый
        // ProductVersion 1.10.0, но разный ProductCode. AllowSameVersionUpgrades разрешает Windows
        // Installer удалить старую превью-сборку и поставить новую вместо перехода в repair;
        // остальные поля повторяют MajorUpgrade.Default.
        MajorUpgrade = new MajorUpgrade
        {
            Schedule = UpgradeSchedule.afterInstallInitialize,
            DowngradeErrorMessage = "A later version of [ProductName] is already installed. Setup will now exit.",
            AllowSameVersionUpgrades = true,
        },
        UpgradeCode = new Guid(UpgradeCode),
        GUID = new Guid(productGuid),
        Version = version,
        Name = ProductIdentity.ProductName,
        OutDir = outputDirectory,
        OutFileName = ProductIdentity.GetMsiBaseName(fullVersion),
        ControlPanelInfo =
        {
            Name = ProductIdentity.ProductName,
            Manufacturer = ProductIdentity.InstallVendor,
            Comments = "Pre-launch manager for Autodesk Revit .addin manifests.",
            HelpLink = ProductIdentity.RepositoryUrl,
        },
        Platform = WixSharp.Platform.x64,
        UI = WUI.WixUI_InstallDir,
        LicenceFile = Path.Combine(AppContext.BaseDirectory, "Resources", "License.rtf"),
        Scope = InstallScope.perMachine,
        Properties =
        [
            new Property("DESKTOPSHORTCUT", "1"),
            new Property("STARTMENUSHORTCUT", "1"),
        ],
        Dirs =
        [
            new InstallDir($@"%ProgramFiles64Folder%\{ProductIdentity.InstallVendor}\{ProductIdentity.ProductName}",
                new Files(Path.Combine(stagingDirectory, "*.*"))),
            new Dir($@"%ProgramMenuFolder%\{ProductIdentity.InstallVendor}",
                new ExeFileShortcut(ProductIdentity.DisplayName, $@"[INSTALLDIR]{ProductIdentity.LauncherExecutableName}", string.Empty)
                {
                    ComponentCondition = "STARTMENUSHORTCUT = \"1\"",
                }),
            new Dir(@"%DesktopFolder%",
                new ExeFileShortcut(ProductIdentity.DisplayName, $@"[INSTALLDIR]{ProductIdentity.LauncherExecutableName}", string.Empty)
                {
                    ComponentCondition = "DESKTOPSHORTCUT = \"1\"",
                }),
        ],
    };

    project.BuildMsi();
}
finally
{
    if (Directory.Exists(stagingDirectory))
        Directory.Delete(stagingDirectory, recursive: true);
}

return 0;

static void CopyRuntimeFiles(string sourceDirectory, string targetDirectory)
{
    foreach (string file in Directory.EnumerateFiles(sourceDirectory, "*", SearchOption.AllDirectories))
    {
        if (file.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase)
            || file.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        string destination = Path.Combine(targetDirectory, Path.GetRelativePath(sourceDirectory, file));
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(file, destination);
    }
}

// Полная SemVer-строка (включая -preview.N) даёт разный ProductCode разным сборкам с одной
// числовой версией. UpgradeCode остаётся общим, поэтому MajorUpgrade видит в них один продукт.
static string GenerateProductGuid(string productName, string fullVersion)
{
    string input = $"{productName}-{fullVersion}";
    byte[] hash = MD5.HashData(Encoding.UTF8.GetBytes(input));
    return new Guid(hash).ToString();
}

// Числовая часть SemVer для MSI: "1.10.0-preview.6" → Version(1, 10, 0).
static bool TryParseNumericVersion(string fullVersion, out Version? version)
{
    version = null;
    int separator = fullVersion.IndexOfAny(['-', '+']);
    string numericPart = separator >= 0 ? fullVersion[..separator] : fullVersion;
    if (numericPart.Split('.').Length != 3 || !Version.TryParse(numericPart, out Version? parsed))
        return false;

    version = new Version(parsed.Major, parsed.Minor, parsed.Build);
    return true;
}
