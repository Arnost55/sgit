using SGit.Git;
namespace SGit.Commands;

public static class StashCommand
{
    public static int Execute(string[] args)
    {
        string sub = args.Length > 0 ? args[0].ToLowerInvariant() : "set";

        GitResult r = sub switch
        {
            "back" or "pop" => GitRunner.Run("stash", "pop"),
            "list"          => GitRunner.Run("stash", "list"),
            _ => GitRunner.Run("stash", "push", "-u", "-m",
                    args.Length > 0 && sub != "set" ? string.Join(" ", args) : $"Set aside {DateTime.Now:yyyy-MM-dd HH:mm}")
        };

        if (r.ExitCode != 0)
        {
            Console.Error.WriteLine((string.IsNullOrWhiteSpace(r.Error) ? r.Output : r.Error).Trim());
            return 1;
        }
        Console.WriteLine(r.Output.Trim());
        return 0;
    }
}