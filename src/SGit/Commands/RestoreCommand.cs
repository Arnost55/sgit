using SGit.Git;
namespace SGit.Commands;

public static class RestoreCommand
{
    public static int Execute(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: sgit restore <id>   (get ids from: sgit history)");
            return 1;
        }

        string id = args[0];
        var check = GitRunner.Run("rev-parse", "--verify", "--quiet", id + "^{commit}");
        if (check.ExitCode != 0)
        {
            Console.Error.WriteLine($"Couldn't find a save with id '{id}'.");
            return 1;
        }
        string sha = check.Output.Trim();

        var dirty = GitRunner.Run("status", "--porcelain");
        if (!string.IsNullOrWhiteSpace(dirty.Output))
        {
            Console.WriteLine("You have unsaved changes, saving them first so nothing is lost...");
            Save.Execute(new[] { "Auto-save before restore" });
        }

        var tree = GitRunner.Run("read-tree", "-u", "--reset", sha);
        if (tree.ExitCode != 0)
        {
            Console.Error.WriteLine(tree.Error.Trim());
            return 1;
        }

        var commit = GitRunner.Run("commit", "-m", $"Restored to {sha[..7]}");
        Console.WriteLine(commit.ExitCode == 0
            ? $"Restored to {sha[..7]}. Your old versions are still in history."
            : "Already identical to that save, nothing to restore.");
        return 0;
    }
}