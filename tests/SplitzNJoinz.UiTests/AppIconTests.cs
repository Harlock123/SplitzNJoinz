using Avalonia.Headless.XUnit;

namespace SplitzNJoinz.UiTests;

/// <summary>The app's icon: packed in for install-desktop, and on the window.</summary>
public sealed class AppIconTests
{
    [Fact]
    public void TheApp_CarriesItsIconPng()
    {
        using var png = typeof(App).Assembly.GetManifestResourceStream("AppIcon.png");
        Assert.NotNull(png);
        var header = new byte[8];
        png.ReadExactly(header);
        Assert.Equal(new byte[] { 0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A }, header);
    }

    [AvaloniaFact]
    public void TheWindow_HasTheIcon()
    {
        var window = new MainWindow();
        Assert.NotNull(window.Icon);
    }
}
