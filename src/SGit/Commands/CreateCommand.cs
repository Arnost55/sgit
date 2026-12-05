using SGit.Git;
namespace SGit.Commands;

public static class Create
{
    public static int Execute(string[] args)
    {
        var inside = GitRunner.Run("rev-parse", "--is-inside-work-tree");
        if (inside.ExitCode == 0)
        {
            Console.WriteLine("This folder is already tracked.");
            return 0;
        }

        var r = GitRunner.Run("init", "-b", "main");
        if (r.ExitCode != 0)
        {
            Console.Error.WriteLine(r.Error.Trim());
            return 1;
        }
        Console.WriteLine("Done. This folder is now tracked. Run 'sgit save' to make your first save.");
        return 0;
    }
}