using System;
using Microsoft.UI.Windowing;
using WinRT.Interop;

namespace WinUISupportLab.Services;

public sealed class WindowService
{
    private readonly AppWindow _appWindow;

    public WindowService(object window)
    {
        var hwnd = WindowNative.GetWindowHandle(window);

        var windowId =
            Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);

        _appWindow = AppWindow.GetFromWindowId(windowId);
    }

    public AppWindow AppWindow => _appWindow;

    public void Resize(int width, int height)
    {
        _appWindow.Resize(
            new Windows.Graphics.SizeInt32
            {
                Width = width,
                Height = height
            });
    }

    public void Move(int x, int y)
    {
        _appWindow.Move(
            new Windows.Graphics.PointInt32
            {
                X = x,
                Y = y
            });
    }

    public void Refresh()
    {
        // Intentionally empty.
        // The caller reads the current AppWindow state.
    }

    public void SetOverlapped()
    {
        _appWindow.SetPresenter(
            AppWindowPresenterKind.Overlapped);
    }

    public void SetFullScreen()
    {
        _appWindow.SetPresenter(
            AppWindowPresenterKind.FullScreen);
    }

    public void SetCompactOverlay()
    {
        _appWindow.SetPresenter(
            AppWindowPresenterKind.CompactOverlay);
    }
}