using SGit.Git;
namespace SGit.Commands;

public static class StatusCommand
{
    public static int Execute(string[] args)
    {
        var r = GitRunner.Run("-c", "core.quotepath=false", "status", "--porcelain", "--untracked-files=all");
        if (r.ExitCode != 0)
        {
            Console.Error.WriteLine(r.Error.Trim());
            return 1;
        }

        var added = new List<string>();
        var changed = new List<string>();
        var removed = new List<string>();

        foreach (var line in r.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length < 4) continue;
            string code = line[..2];
            string path = line[3..].Trim('"');

            if (code == "??" || code.Contains('A')) added.Add(path);
            else if (code.Contains('D')) removed.Add(path);
            else changed.Add(path);   // M, R, T, etc.
        }

        var last = GitRunner.Run("log", "-1", "--format=%cr");
        if (last.ExitCode == 0 && !string.IsNullOrWhiteSpace(last.Output))
            Console.WriteLine($"Last save: {last.Output.Trim()}");
        else
            Console.WriteLine("No saves yet.");

        if (added.Count + changed.Count + removed.Count == 0)
        {
            Console.WriteLine("Everything is saved. Nothing changed.");
            return 0;
        }

        Print("New", added);
        Print("Changed", changed);
        Print("Deleted", removed);
        Console.WriteLine("\nRun 'sgit save' to keep these changes.");
        return 0;
    }

    static void Print(string title, List<string> items)
    {
        if (items.Count == 0) return;
        Console.WriteLine($"\n{title} ({items.Count}):");
        foreach (var i in items) Console.WriteLine($"  {i}");
    }
}