using System;
using System.IO;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;
using WinRT.Interop;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Views;

//
// В WPF иконку, размеры, положение на экране и прозрачность окна задают свойства Window прямо в XAML
// (Icon, Width, Height, MinWidth, MinHeight, WindowStartupLocation, Opacity). У Window в WinUI 3 таких
// свойств нет: окном как таковым управляет AppWindow, а чего не умеет и он, делаем средствами Win32.
//
internal static class WindowExtensions
{
    public static void SetPuzzleIcon(this Window window) =>
        window.AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Images", "Puzzle15.ico"));

    // Аналог Width и Height из WPF. Размеры задаются в DIP (1/96 дюйма), как в XAML.
    public static void SetSize(this Window window, double width, double height) =>
        window.AppWindow.Resize(new SizeInt32(ToPixels(window, width), ToPixels(window, height)));

    // Аналог MinWidth и MinHeight из WPF
    public static void SetMinSize(this Window window, double minWidth, double minHeight)
    {
        if (window.AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.PreferredMinimumWidth = ToPixels(window, minWidth);
            presenter.PreferredMinimumHeight = ToPixels(window, minHeight);
        }
    }

    // Аналог WindowStartupLocation="CenterScreen" из WPF
    public static void CenterOnScreen(this Window window)
    {
        RectInt32 workArea = DisplayArea.GetFromWindowId(window.AppWindow.Id, DisplayAreaFallback.Nearest).WorkArea;
        SizeInt32 size = window.AppWindow.Size;
        window.AppWindow.Move(new PointInt32(
            workArea.X + (workArea.Width - size.Width) / 2,
            workArea.Y + (workArea.Height - size.Height) / 2));
    }

    // Доводит до конца WindowStyle="None" из WPF: окно совсем без рамки и с прямыми углами.
    // SetBorderAndTitleBar(false, false) у OverlappedPresenter убирает заголовок, но оставляет тонкую рамку
    // (WS_DLGFRAME), а Windows 11 к тому же скругляет окну углы. Рамка отнимает место у содержимого окна,
    // а скругленные углы срезают его края, поэтому убираем рамку из стиля окна и просим DWM не скруглять углы.
    public static void RemoveFrame(this Window window)
    {
        nint hWnd = WindowNative.GetWindowHandle(window);
        int style = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_STYLE);
        NativeMethods.SetWindowLong(hWnd, NativeMethods.GWL_STYLE, style & ~(NativeMethods.WS_CAPTION | NativeMethods.WS_THICKFRAME));
        // Новая рамка вступает в силу только после SWP_FRAMECHANGED; размер окна при этом не меняется
        NativeMethods.SetWindowPos(hWnd, 0, 0, 0, 0, 0,
            NativeMethods.SWP_FRAMECHANGED | NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE |
            NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE);

        // В Windows 10 углы и так прямые, и там DWM вернет ошибку, которую можно не проверять
        int cornerPreference = NativeMethods.DWMWCP_DONOTROUND;
        NativeMethods.DwmSetWindowAttribute(
            hWnd, NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE, ref cornerPreference, sizeof(int));
    }

    // Аналог Opacity окна из WPF: прозрачность окна целиком, от 0 (не видно) до 1 (непрозрачно).
    // Делаем окно многослойным (layered), и тогда Windows сама смешивает его с тем, что под ним.
    public static void SetOpacity(this Window window, double opacity)
    {
        nint hWnd = WindowNative.GetWindowHandle(window);
        int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
        if ((exStyle & NativeMethods.WS_EX_LAYERED) == 0)
            NativeMethods.SetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE, exStyle | NativeMethods.WS_EX_LAYERED);
        NativeMethods.SetLayeredWindowAttributes(
            hWnd, 0, (byte)Math.Round(Math.Clamp(opacity, 0, 1) * 255), NativeMethods.LWA_ALPHA);
    }

    // AppWindow меряет всё в физических пикселях, поэтому DIP переводим в пиксели
    // с учетом масштаба монитора, на котором сейчас окно
    private static int ToPixels(Window window, double dips) =>
        (int)Math.Round(dips * NativeMethods.GetDpiForWindow(WindowNative.GetWindowHandle(window)) / 96.0);
}
