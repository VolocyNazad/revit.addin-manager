using ModularPipelines.Attributes;
using ModularPipelines.Options;

namespace Revit.AddinManager.Build.Modules;

[DependsOn<ResolveVersioningModule>]
public sealed class CompileProjectModule : Module<string>
{
    protected override async Task<string?> ExecuteAsync(
        IModuleContext context,
        CancellationToken cancellationToken)
    {
        var versioning = (await context.GetModule<ResolveVersioningModule>()).ValueOrDefault!;

        await context.Shell.Command.ExecuteCommandLineTool(
            new GenericCommandLineToolOptions("dotnet")
            {
                Arguments =
                [
                    "build",
                    BuildPaths.LauncherProject,
                    "--configuration", BuildPaths.ReleaseConfiguration,
                    "--nologo",
                    "--consoleLoggerParameters:ErrorsOnly;Summary",
                    $"-p:Version={versioning.Version}",
                    // Временно, пока Setup.exe не подписан Authenticode: разрешаем лаунчеру
                    // устанавливать неподписанное скачанное обновление после согласия пользователя.
                    // Убрать вместе с ALLOW_UNSIGNED_UPDATES в AddinManager.Launcher.csproj,
                    // когда подпись появится в пайплайне (docs/policies/releases.md).
                    "-p:AllowUnsignedUpdates=true",
                    "-p:DebugType=None",
                    "-p:DebugSymbols=false",
                    "-p:GenerateDocumentationFile=false"
                ]
            }, cancellationToken: cancellationToken);

        return BuildPaths.GetLauncherOutput();
    }
}
