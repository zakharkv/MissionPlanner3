namespace MissionPlanner.App.Core;

/// <summary>
/// Where and how big a window opens so that it fits the screen it opens on. Everything is in
/// device-independent units (the screen's pixels divided by its scaling): a 1920x1080 screen at
/// 150% has only 1280x720 of them, less the taskbar, so a fixed window size cannot fit every screen.
/// </summary>
/// <param name="Width">Client width.</param>
/// <param name="Height">Client height (the title bar comes on top).</param>
/// <param name="MinWidth">The window's minimum width, cut down to what the screen can show.</param>
/// <param name="MinHeight">The window's minimum height, cut down to what the screen can show.</param>
/// <param name="X">Left edge of the window frame, centred in the working area.</param>
/// <param name="Y">Top edge of the window frame (the title bar), centred in the working area.</param>
/// <param name="Maximize">The screen is too small for a comfortable window: open it maximized.</param>
public readonly record struct WindowFit(
    double Width, double Height, double MinWidth, double MinHeight, double X, double Y, bool Maximize)
{
    /// <summary>Part of the working area a fitted window may take, so its edges stay clear of the screen's.</summary>
    public const double ScreenShare = 0.9;

    /// <summary>
    /// Fits a window to a screen's working area (the screen less the taskbar).
    /// </summary>
    /// <param name="areaX">Working area left, in device-independent units.</param>
    /// <param name="areaY">Working area top.</param>
    /// <param name="areaWidth">Working area width.</param>
    /// <param name="areaHeight">Working area height.</param>
    /// <param name="preferredWidth">The client size the window opens at when the screen has room for it.</param>
    /// <param name="preferredHeight">The client size the window opens at when the screen has room for it.</param>
    /// <param name="minWidth">The window's own minimum client size.</param>
    /// <param name="minHeight">The window's own minimum client size.</param>
    /// <param name="comfortableWidth">Below this client size the window opens maximized instead.</param>
    /// <param name="comfortableHeight">Below this client size the window opens maximized instead.</param>
    /// <param name="titleBarHeight">Height of the title bar and frame above and below the client area.</param>
    public static WindowFit For(
        double areaX, double areaY, double areaWidth, double areaHeight,
        double preferredWidth, double preferredHeight,
        double minWidth, double minHeight,
        double comfortableWidth, double comfortableHeight,
        double titleBarHeight)
    {
        // what the client area can be at most: the whole working area less the title bar
        var maxWidth = Math.Max(0, areaWidth);
        var maxHeight = Math.Max(0, areaHeight - titleBarHeight);

        var fitMinWidth = Math.Min(minWidth, maxWidth);
        var fitMinHeight = Math.Min(minHeight, maxHeight);

        var width = Math.Max(fitMinWidth, Math.Min(preferredWidth, areaWidth * ScreenShare));
        var height = Math.Max(fitMinHeight, Math.Min(preferredHeight, areaHeight * ScreenShare - titleBarHeight));

        var x = areaX + (areaWidth - width) / 2;
        var y = areaY + Math.Max(0, (areaHeight - (height + titleBarHeight)) / 2);

        var maximize = width < comfortableWidth || height < comfortableHeight;

        return new WindowFit(width, height, fitMinWidth, fitMinHeight, x, y, maximize);
    }
}
