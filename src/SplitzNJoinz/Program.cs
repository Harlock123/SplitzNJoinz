using System.Runtime.InteropServices;
using Avalonia;
using SplitzNJoinz.Core.Desktop;

namespace SplitzNJoinz;

internal static class Program
{
    /// <summary>"1.1.0", from the project's Version.</summary>
    public static string Version =>
        typeof(Program).Assembly.GetName().Version is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : "?";

    [STAThread]
    public static int Main(string[] args)
    {
        // Linux: put Splitz_n_Joinz in the app launcher, with its icon (or take it out).
        if (DesktopEntry.IsCommand(args))
            return DesktopCommand(args[0].ToLowerInvariant());

        // Lets a build check that a packed program starts (the macOS one is run on the Mac runner).
        if (args is ["--version" or "-v"])
        {
            AttachParentConsole();
            Console.WriteLine($"Splitz_n_Joinz {Version}");
            return 0;
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        return 0;
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    private static int DesktopCommand(string command)
    {
        AttachParentConsole();

        if (!OperatingSystem.IsLinux())
        {
            Console.Error.WriteLine($"{command} is for Linux desktops; on Windows and macOS the app has its icon already.");
            return 2;
        }

        var dataHome = DesktopEntry.DataHome(
            Environment.GetEnvironmentVariable("XDG_DATA_HOME"),
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

        try
        {
            if (command == DesktopEntry.UninstallCommand)
            {
                var removed = DesktopEntry.Uninstall(dataHome);
                Console.WriteLine(removed.Count == 0
                    ? "There was no desktop entry to remove."
                    : "Removed " + string.Join(" and ", removed) + ".");
                return 0;
            }

            if (Environment.ProcessPath is not { } executable)
            {
                Console.Error.WriteLine("Can't tell where this program is, so there's nothing to point the entry at.");
                return 1;
            }

            using var png = typeof(Program).Assembly.GetManifestResourceStream("AppIcon.png")!;
            using var bytes = new MemoryStream();
            png.CopyTo(bytes);
            var written = DesktopEntry.Install(dataHome, executable, bytes.ToArray());
            Console.WriteLine(
                $"Splitz_n_Joinz is in the app launcher now ({written[0]}), with its icon. If you move the program, run install-desktop again.");
            return 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            var verb = command == DesktopEntry.UninstallCommand ? "remove" : "write";
            Console.Error.WriteLine($"Couldn't {verb} the desktop entry: {ex.Message}");
            return 1;
        }
    }

    /// <summary>A GUI program on Windows has no console of its own: borrow the one it was started from.</summary>
    private static void AttachParentConsole()
    {
        if (OperatingSystem.IsWindows()) AttachConsole(-1);
    }

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AttachConsole(int processId);
}
