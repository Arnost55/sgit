using SGit.Commands;
using SGit.Config;
using SGit.Git;

// load or create the settings (also makes sure the config file exists)
var settings = ConfigManager.LoadOrCreate();

if (args.Length == 0)
{
    ShowHelp();
    return 0;
}

string command = args[0].ToLowerInvariant();
string[] rest = args[1..];

// these work outside a tracked folder
string[] noRepoNeeded = { "init", "install", "help", "--help", "-h" };

if (!noRepoNeeded.Contains(command))
{
    var inside = GitRunner.Run("rev-parse", "--is-inside-work-tree");
    if (inside.ExitCode != 0)
    {
        Console.Error.WriteLine("This folder isn't tracked yet. Run 'sgit init' first.");
        return 1;
    }
}

switch (command)
{
    case "init":    return Create.Execute(rest);
    case "save":    return Save.Execute(rest);
    case "status":  return StatusCommand.Execute(rest);
    case "restore": return RestoreCommand.Execute(rest);
    case "stash":   return StashCommand.Execute(rest);

    case "history":
        HistoryCommand.Execute();
        return 0;

    case "install":
        GitInstall.Install();
        return 0;

    case "help":
    case "--help":
    case "-h":
        ShowHelp();
        return 0;

    default:
        Console.Error.WriteLine($"Unknown command: {command}");
        Console.Error.WriteLine("Run 'sgit help' to see what's available.");
        return 1;
}

static void ShowHelp()
{
    Console.WriteLine("""
        SGit - Simple Git for Everyone

        Usage:
            sgit <command> [arguments]

        Commands:
            init                  Start tracking this folder
            save [message]        Save the current state of your files
            status                Show what changed since your last save
            history               Show your past saves
            restore <id>          Go back to an older save (nothing is lost)
            stash [message]       Set your changes aside for later
            stash back            Bring set-aside changes back
            stash list            Show what's set aside
            install               Install Git on this computer
            help                  Show this help message
        """);
}