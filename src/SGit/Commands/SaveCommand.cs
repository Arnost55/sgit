using SGit.Git;
using SGit.Config;


namespace SGit.Commands;


public static class Save
{
    public static int Execute(string[] args)
    {
        string? message = null;
        var extra = new List<string>();

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "-m": case "--message":
                    if (i + 1 >= args.Length)
                    {
                        Console.Error.WriteLine("missing message after -m");
                        return 1;
                    }
                    message = args[++i];
                    break;
                default:
                    if (!args[i].StartsWith("-")) message = (message is null ? "" : message + " ") + args[i];
                    else extra.Add(args[i]);
                    break;
            }
        }

        message ??= $"Saved {DateTime.Now:yyyy-MM-dd HH:mm}";

        var add = GitRunner.Run(new[] { "add", "-A" });
        if (!add.Success) { Console.Error.WriteLine(add.Error); return 1; }

        var commitArgs = new List<string> { "commit", "-m", message };
        commitArgs.AddRange(extra);
        var commit = GitRunner.Run(commitArgs.ToArray());

        Console.WriteLine(commit.Success ? $"Saved: {message}" : commit.Error);
        return commit.Success ? 0 : 1;
    }
}

