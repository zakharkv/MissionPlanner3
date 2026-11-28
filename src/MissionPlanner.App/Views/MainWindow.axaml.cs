using System.Linq;
using Avalonia;
using Avalonia.Controls;
using MissionPlanner.App.Core;

namespace MissionPlanner.App.Views;

public sealed partial class MainWindow : Window
{
    // below this the window opens maximized: a smaller one would cramp the map, HUD and setup screens
    private const double ComfortableWidth = 1280, ComfortableHeight = 720;

    // title bar and frame around the client area, which Width/Height do not count; the real
    // value is only known once the window is shown, this covers Windows 10/11 and the Linux desktops
    private const double TitleBarHeight = 32;

    public MainWindow()
    {
        InitializeComponent();
        FitToScreen();
    }

    /// <summary>
    /// Sizes and centres the window for the screen it opens on. The size in the XAML is only the
    /// preferred one: a Full HD screen at 150% has about 1280x690 to give, and Avalonia does not
    /// shrink a window to fit, so a fixed size would put the title bar or the bottom off screen.
    /// </summary>
    private void FitToScreen()
    {
        var screen = Screens.Primary ?? Screens.All.FirstOrDefault();
        if (screen is null || screen.Scaling <= 0) return; // no screen info: Avalonia centres it as it can

        var scaling = screen.Scaling;
        var area = screen.WorkingArea;
        var fit = WindowFit.For(
            area.X / scaling, area.Y / scaling, area.Width / scaling, area.Height / scaling,
            Width, Height, MinWidth, MinHeight,
            ComfortableWidth, ComfortableHeight, TitleBarHeight);

        MinWidth = fit.MinWidth;
        MinHeight = fit.MinHeight;
        Width = fit.Width;
        Height = fit.Height;
        WindowStartupLocation = WindowStartupLocation.Manual;
        Position = new PixelPoint((int)(fit.X * scaling), (int)(fit.Y * scaling));
        // the fitted size stays as the restored size
        if (fit.Maximize) WindowState = WindowState.Maximized;
    }
}
