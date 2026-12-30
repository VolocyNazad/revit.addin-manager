using System.IO;
using AddinManager.Core.Abstractions;
using Microsoft.Extensions.Options;
using ModularPipelines.Attributes;
using ModularPipelines.DotNet.Extensions;
using ModularPipelines.DotNet.Options;
using ModularPipelines.Options;
using Shouldly;

namespace Revit.AddinManager.Build.Modules;

[DependsOn<CompileProjectModule>]
[DependsOn<ResolveVersioningModule>]
public sealed class CreateInstallersModule(IOptions<BuildOptions> options) : Module
{
    protected override async Task ExecuteModuleAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var versioning = (await context.GetModule<ResolveVersioningModule>()).ValueOrDefault!;

        await context.DotNet().Build(new DotNetBuildOptions
        {
            ProjectSolution = BuildPaths.InstallerProject,
            Configuration = BuildPaths.ReleaseConfiguration
        }, cancellationToken: cancellationToken);

        string installer = BuildPaths.GetInstallerExecutable();
        File.Exists(installer).ShouldBeTrue($"Installer generator was not found: {installer}");

        string outputDirectory = Path.GetFullPath(options.Value.OutputDirectory, BuildPaths.Root);
        Directory.CreateDirectory(outputDirectory);

        string sourceDirectory = (await context.GetModule<CompileProjectModule>()).ValueOrDefault!;
        Directory.Exists(sourceDirectory).ShouldBeTrue($"Build output was not found: {sourceDirectory}");

        await context.Shell.Command.ExecuteCommandLineTool(
            new GenericCommandLineToolOptions(installer)
            {
                Arguments =
                [
                    versioning.Version,
                    sourceDirectory,
                    outputDirectory
                ]
            }, cancellationToken: cancellationToken);

        string msiPath = BuildPaths.MsiPath(outputDirectory, versioning.Version);
        File.Exists(msiPath).ShouldBeTrue($"MSI was not created: {msiPath}");

        string publishDirectory = Path.Combine(Path.GetTempPath(), $"RevitAddinManager-setup-{Guid.NewGuid():N}");
        try
        {
            await context.Shell.Command.ExecuteCommandLineTool(
                new GenericCommandLineToolOptions("dotnet")
                {
                    Arguments =
                    [
                        "publish",
                        BuildPaths.SetupProject,
                        "--configuration", BuildPaths.ReleaseConfiguration,
                        "--nologo",
                        "--runtime", "win-x64",
                        "--self-contained", "false",
                        "-p:PublishSingleFile=true",
                        "-p:IncludeNativeLibrariesForSelfExtract=true",
                        $"-p:MsiPath={msiPath}",
                        $"-p:Version={versioning.Version}",
                        "-p:DebugType=None",
                        "-p:DebugSymbols=false",
                        "-p:GenerateDocumentationFile=false",
                        "-o", publishDirectory
                    ]
                }, cancellationToken: cancellationToken);

            string publishedSetup = Path.Combine(publishDirectory, ProductIdentity.SetupExecutableName);
            File.Exists(publishedSetup).ShouldBeTrue($"Setup executable was not published: {publishedSetup}");

            string setupPath = BuildPaths.SetupAssetPath(outputDirectory, versioning.Version);
            File.Copy(publishedSetup, setupPath, overwrite: true);
            File.Exists(setupPath).ShouldBeTrue($"Setup executable was not created: {setupPath}");
        }
        finally
        {
            if (Directory.Exists(publishDirectory))
                Directory.Delete(publishDirectory, recursive: true);
        }
    }
}
