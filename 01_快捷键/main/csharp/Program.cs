using System.Diagnostics;
using System.Text;

namespace SingleHandShortcutInstaller;

internal static class Program
{
    private static int Main(string[] args)
    {
        string modeArg = "-ll";
        string? pgpPath = null;
        string? supportPath = null;

        if (args.Length > 0)
        {
            string mode = args[0].Trim().ToLowerInvariant();
            if (mode is "rr" or "-rr" or "right")
            {
                modeArg = "-rr";
            }
            else if (mode is "ll" or "-ll" or "left")
            {
                modeArg = "-ll";
            }
            else if (mode is "-h" or "--help" or "help")
            {
                PrintUsage();
                return 0;
            }
            else
            {
                Console.Error.WriteLine($"Unknown mode: {args[0]}");
                PrintUsage();
                return 2;
            }
        }

        if (args.Length > 1)
        {
            pgpPath = args[1];
        }

        if (args.Length > 2)
        {
            supportPath = args[2];
        }

        string baseDir = AppContext.BaseDirectory;
        string scriptRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", ".."));
        string installerPath = Path.Combine(scriptRoot, "install_singlehand_shortcuts.bat");

        if (!File.Exists(installerPath))
        {
            Console.Error.WriteLine($"Installer not found: {installerPath}");
            return 1;
        }

        string cmdArgs = BuildCmdArguments(installerPath, modeArg, pgpPath, supportPath);

        var startInfo = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = cmdArgs,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            WorkingDirectory = scriptRoot
        };

        using var process = new Process { StartInfo = startInfo };
        process.OutputDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Console.WriteLine(e.Data);
            }
        };
        process.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Console.Error.WriteLine(e.Data);
            }
        };

        Console.WriteLine($"Invoking installer: {installerPath} {modeArg}");
        if (!string.IsNullOrWhiteSpace(pgpPath))
        {
            Console.WriteLine($"Using acad.pgp: {pgpPath}");
        }
        if (!string.IsNullOrWhiteSpace(supportPath))
        {
            Console.WriteLine($"Using support dir: {supportPath}");
        }

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        process.WaitForExit();

        return process.ExitCode;
    }

    private static string BuildCmdArguments(string installerPath, string modeArg, string? pgpPath, string? supportPath)
    {
        var sb = new StringBuilder();
        sb.Append("/c ");
        sb.Append(Quote(installerPath));
        sb.Append(' ');
        sb.Append(modeArg);

        if (!string.IsNullOrWhiteSpace(pgpPath))
        {
            sb.Append(" --pgp ");
            sb.Append(Quote(pgpPath));
        }

        if (!string.IsNullOrWhiteSpace(supportPath))
        {
            sb.Append(" --support ");
            sb.Append(Quote(supportPath));
        }

        return sb.ToString();
    }

    private static string Quote(string value)
    {
        if (value.Contains('"'))
        {
            value = value.Replace("\"", "\\\"");
        }

        return $"\"{value}\"";
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run -- [ll|rr] [acad.pgp path] [Support path]");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  dotnet run -- ll");
        Console.WriteLine("  dotnet run -- rr");
        Console.WriteLine("  dotnet run -- rr \"C:\\Users\\name\\...\\acad.pgp\" \"C:\\Users\\name\\...\\Support\"");
    }
}
