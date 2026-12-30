namespace Revit.AddinManager.Setup.Models;

/// <summary>The command line switches accepted by the setup bootstrapper.</summary>
public sealed record SetupArguments
{
    /// <summary>Gets whether the setup runs without a window.</summary>
    public bool Silent { get; init; }

    /// <summary>Gets the desktop shortcut override; <see langword="null"/> keeps the scenario default.</summary>
    public bool? DesktopShortcut { get; init; }

    /// <summary>Gets the Start menu shortcut override; <see langword="null"/> keeps the scenario default.</summary>
    public bool? StartMenuShortcut { get; init; }

    /// <summary>Gets whether the launcher starts after a silent install.</summary>
    public bool Launch { get; init; }

    /// <summary>Gets the installation directory override.</summary>
    public string? InstallDirectory { get; init; }

    /// <summary>Gets the setup log path override.</summary>
    public string? LogPath { get; init; }

    /// <summary>Gets an explicit MSI path, used for local previewing without an embedded payload.</summary>
    public string? MsiPath { get; init; }

    /// <summary>Parses the process arguments, ignoring switches it does not know.</summary>
    /// <param name="args">The raw arguments without the executable name.</param>
    /// <returns>The parsed switch set.</returns>
    public static SetupArguments Parse(IReadOnlyList<string> args)
    {
        SetupArguments result = new();
        for (int index = 0; index < args.Count; index++)
        {
            string argument = args[index];
            switch (argument.ToLowerInvariant())
            {
                case "--silent":
                case "/s":
                    result = result with { Silent = true };
                    break;
                case "--desktop-shortcut":
                    result = result with { DesktopShortcut = true };
                    break;
                case "--no-desktop-shortcut":
                    result = result with { DesktopShortcut = false };
                    break;
                case "--start-menu-shortcut":
                    result = result with { StartMenuShortcut = true };
                    break;
                case "--no-start-menu-shortcut":
                    result = result with { StartMenuShortcut = false };
                    break;
                case "--launch":
                    result = result with { Launch = true };
                    break;
                case "--dir":
                    result = result with { InstallDirectory = NextValue(args, ref index, argument) };
                    break;
                case "--log":
                    result = result with { LogPath = NextValue(args, ref index, argument) };
                    break;
                case "--msi":
                    result = result with { MsiPath = NextValue(args, ref index, argument) };
                    break;
                default:
                    break;
            }
        }

        return result;
    }

    private static string NextValue(IReadOnlyList<string> args, ref int index, string argument)
    {
        if (index + 1 >= args.Count)
            throw new ArgumentException($"Missing value after '{argument}'.", nameof(args));

        index++;
        return args[index];
    }
}
