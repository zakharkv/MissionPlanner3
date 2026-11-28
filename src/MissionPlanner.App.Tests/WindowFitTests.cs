using MissionPlanner.App.Core;

namespace MissionPlanner.App.Tests;

[TestClass]
public class WindowFitTests
{
    // the main window's own numbers (MainWindow.axaml.cs)
    private const double PreferredWidth = 1440, PreferredHeight = 900;
    private const double MinWidth = 1000, MinHeight = 640;
    private const double ComfortableWidth = 1280, ComfortableHeight = 720;
    private const double TitleBar = 32;

    private static WindowFit Fit(double x, double y, double w, double h) =>
        WindowFit.For(x, y, w, h, PreferredWidth, PreferredHeight, MinWidth, MinHeight,
            ComfortableWidth, ComfortableHeight, TitleBar);

    // a 1920x1080 screen less a 48 px taskbar, at each Windows scaling, in device-independent units
    [TestMethod]
    [DataRow(1.00)]
    [DataRow(1.25)]
    [DataRow(1.50)]
    [DataRow(1.75)]
    [DataRow(2.00)]
    public void FullHdScreenAtAnyScalingHoldsTheWholeWindow(double scaling)
    {
        var w = 1920 / scaling;
        var h = (1080 - 48) / scaling;

        var fit = Fit(0, 0, w, h);

        AssertInside(fit, 0, 0, w, h);
    }

    [TestMethod]
    public void BigScreenGetsThePreferredSizeCentred()
    {
        var fit = Fit(0, 0, 2560, 1392);

        Assert.AreEqual(PreferredWidth, fit.Width);
        Assert.AreEqual(PreferredHeight, fit.Height);
        Assert.AreEqual(MinWidth, fit.MinWidth);
        Assert.AreEqual(MinHeight, fit.MinHeight);
        Assert.AreEqual((2560 - PreferredWidth) / 2, fit.X);
        Assert.AreEqual((1392 - PreferredHeight - TitleBar) / 2, fit.Y);
        Assert.IsFalse(fit.Maximize);
    }

    [TestMethod]
    public void FullHdAt100PercentOpensAsAWindow()
    {
        var fit = Fit(0, 0, 1920, 1032);

        Assert.AreEqual(PreferredWidth, fit.Width);
        Assert.IsFalse(fit.Maximize);
        AssertInside(fit, 0, 0, 1920, 1032);
    }

    [TestMethod]
    public void LaptopAt125PercentOpensMaximized()
    {
        // 1920x1080 at 125%: 1536x826 less the taskbar, too short for a 720-high window with room around it
        var fit = Fit(0, 0, 1536, 825.6);

        Assert.IsTrue(fit.Maximize);
        AssertInside(fit, 0, 0, 1536, 825.6);
    }

    [TestMethod]
    public void MinimumSizeIsCutToATinyScreen()
    {
        // 1920x1080 at 175%: the window's own 640 minimum height would push the title bar off screen
        var fit = Fit(0, 0, 1097.1, 589.7);

        Assert.IsTrue(fit.MinHeight < MinHeight);
        Assert.AreEqual(589.7 - TitleBar, fit.MinHeight, 1e-9);
        Assert.IsTrue(fit.Maximize);
        AssertInside(fit, 0, 0, 1097.1, 589.7);
    }

    [TestMethod]
    public void SecondScreenWithTaskbarOnTopKeepsItsOffset()
    {
        var fit = Fit(1920, 40, 1920, 1040);

        Assert.AreEqual(1920 + (1920 - PreferredWidth) / 2, fit.X);
        AssertInside(fit, 1920, 40, 1920, 1040);
    }

    private static void AssertInside(WindowFit fit, double x, double y, double w, double h)
    {
        Assert.IsTrue(fit.MinWidth <= fit.Width && fit.MinHeight <= fit.Height, $"size {fit} under its minimum");
        Assert.IsTrue(fit.X >= x && fit.X + fit.Width <= x + w + 1e-9, $"{fit} runs off the sides of {w}x{h}");
        Assert.IsTrue(fit.Y >= y && fit.Y + TitleBar + fit.Height <= y + h + 1e-9, $"{fit} runs off the top or bottom of {w}x{h}");
        Assert.IsTrue(fit.MinHeight + TitleBar <= h + 1e-9, $"minimum height of {fit} does not fit {h}");
    }
}
