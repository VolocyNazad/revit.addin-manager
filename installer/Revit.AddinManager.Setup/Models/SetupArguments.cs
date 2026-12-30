namespace Revit.AddinManager.Setup.Models;

/// <summary>Ключи командной строки, принимаемые загрузчиком установщика.</summary>
public sealed record SetupArguments
{
    /// <summary>Получает, запускается ли установщик без окна.</summary>
    public bool Silent { get; init; }

    /// <summary>Получает переопределение ярлыка на рабочем столе; <see langword="null"/> сохраняет значение сценария по умолчанию.</summary>
    public bool? DesktopShortcut { get; init; }

    /// <summary>Получает переопределение ярлыка в меню «Пуск»; <see langword="null"/> сохраняет значение сценария по умолчанию.</summary>
    public bool? StartMenuShortcut { get; init; }

    /// <summary>Получает, запускается ли лаунчер после тихой установки.</summary>
    public bool Launch { get; init; }

    /// <summary>Получает переопределение каталога установки.</summary>
    public string? InstallDirectory { get; init; }

    /// <summary>Получает переопределение пути к журналу установщика.</summary>
    public string? LogPath { get; init; }

    /// <summary>Получает явный путь к MSI-файлу, используемый для локального предпросмотра без встроенного пакета.</summary>
    public string? MsiPath { get; init; }

    /// <summary>Разбирает аргументы процесса, игнорируя неизвестные ключи.</summary>
    /// <param name="args">Необработанные аргументы без имени исполняемого файла.</param>
    /// <returns>Разобранный набор ключей.</returns>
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
