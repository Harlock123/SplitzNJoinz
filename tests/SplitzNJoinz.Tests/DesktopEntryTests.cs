using SplitzNJoinz.Core.Desktop;

namespace SplitzNJoinz.Tests;

/// <summary>The Linux desktop entry (install-desktop).</summary>
public class DesktopEntryTests
{
    [Fact]
    public void TheEntry_RunsTheProgram_WithItsIcon_AndMatchesItsWindow()
    {
        var text = DesktopEntry.Text("/opt/splitz/Splitz_n_Joinz", "/home/me/.local/share/icons/hicolor/512x512/apps/splitznjoinz.png");
        var lines = text.Split('\n');
        Assert.Equal("[Desktop Entry]", lines[0]);
        Assert.Contains("Type=Application", lines);
        Assert.Contains("Name=Splitz_n_Joinz", lines);
        Assert.Contains("Exec=\"/opt/splitz/Splitz_n_Joinz\"", lines);
        Assert.Contains("TryExec=/opt/splitz/Splitz_n_Joinz", lines);
        Assert.Contains("Icon=/home/me/.local/share/icons/hicolor/512x512/apps/splitznjoinz.png", lines);
        Assert.Contains("Terminal=false", lines);
        // Avalonia's X11 window class is the assembly name, the executable's name.
        Assert.Contains("StartupWMClass=Splitz_n_Joinz", lines);
        Assert.DoesNotContain('\r', text);
    }

    [Theory]
    [InlineData("/opt/My Tools/splitz", "\"/opt/My Tools/splitz\"")]
    [InlineData("/opt/a\"b/splitz", "\"/opt/a\\\\\"b/splitz\"")]          // " escaped, and that backslash once more
    [InlineData("/opt/$HOME/splitz", "\"/opt/\\\\$HOME/splitz\"")]
    [InlineData("/opt/100%/splitz", "\"/opt/100%%/splitz\"")]             // % starts a field code
    public void Exec_QuotesThePath_AsTheSpecSays(string path, string expected) =>
        Assert.Equal(expected, DesktopEntry.Quote(path));

    [Fact]
    public void Install_WritesTheEntryAndIcon_AndUninstallTakesThemAway()
    {
        var home = Directory.CreateTempSubdirectory("splitz-desktop-");
        try
        {
            var written = DesktopEntry.Install(home.FullName, "/opt/splitz/Splitz_n_Joinz", [1, 2, 3]);
            Assert.Equal([Path.Combine(home.FullName, "applications", "splitznjoinz.desktop"),
                          Path.Combine(home.FullName, "icons", "hicolor", "512x512", "apps", "splitznjoinz.png")], written);
            Assert.Equal([1, 2, 3], File.ReadAllBytes(written[1]));
            Assert.Contains("Icon=" + written[1], File.ReadAllText(written[0]));

            DesktopEntry.Install(home.FullName, "/elsewhere/Splitz_n_Joinz", [4]);   // again, after moving: replaced
            Assert.Contains("TryExec=/elsewhere/Splitz_n_Joinz", File.ReadAllText(written[0]));

            Assert.Equal(written, DesktopEntry.Uninstall(home.FullName));
            Assert.False(File.Exists(written[0]));
            Assert.Empty(DesktopEntry.Uninstall(home.FullName));
        }
        finally { home.Delete(recursive: true); }
    }

    [Fact]
    public void TheDataFolder_IsXdgDataHome_ElseLocalShare()
    {
        Assert.Equal("/data", DesktopEntry.DataHome("/data", "/home/me"));
        Assert.Equal(Path.Combine("/home/me", ".local", "share"), DesktopEntry.DataHome(null, "/home/me"));
        Assert.Equal(Path.Combine("/home/me", ".local", "share"), DesktopEntry.DataHome("relative/path", "/home/me")); // the spec ignores those
    }

    [Fact]
    public void TheCommands_AreRecognised_AndNothingElse()
    {
        Assert.True(DesktopEntry.IsCommand(["install-desktop"]));
        Assert.True(DesktopEntry.IsCommand(["Uninstall-Desktop"]));
        Assert.False(DesktopEntry.IsCommand(["install-desktop.001"]));
        Assert.False(DesktopEntry.IsCommand([]));
    }
}
