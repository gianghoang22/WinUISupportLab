using Microsoft.UI;
using Microsoft.UI.Windowing;
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Windows.ApplicationModel;
using WinRT.Interop;
using WinUISupportLab.Models;

namespace WinUISupportLab.Services;

public sealed class PlatformInfoService
{
    public PlatformInfo GetPlatformInfo(object window)
    {
        var hwnd = WindowNative.GetWindowHandle(window);

        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);

        var appWindow = AppWindow.GetFromWindowId(windowId);

        return new PlatformInfo
        {
            ApplicationName =
                Assembly.GetEntryAssembly()?.GetName().Name
                ?? "Unknown",

            Architecture =
                RuntimeInformation.ProcessArchitecture.ToString(),

            DotNetVersion =
                Environment.Version.ToString(),

            WindowsVersion =
                Environment.OSVersion.Version.ToString(),

            WindowsBuild =
                Environment.OSVersion.Version.Build.ToString(),

            WindowsAppSdkVersion =
                GetWindowsAppSdkVersion(),

            IsPackaged =
                IsPackaged(),

            PackageName =
                GetPackageName(),

            PackageFullName =
                GetPackageFullName(),

            Hwnd =
                FormatHwnd(hwnd),

            WindowId =
                FormatWindowId(windowId),

            AppWindowId =
                appWindow.Id.Value.ToString(),

            Position =
                $"X: {appWindow.Position.X}, Y: {appWindow.Position.Y}",

            Size =
                $"Width: {appWindow.Size.Width}, Height: {appWindow.Size.Height}",

            Presenter =
                appWindow.Presenter.Kind.ToString()
        };
    }

    private static string FormatHwnd(IntPtr hwnd)
    {
        return hwnd == IntPtr.Zero
            ? "Unavailable"
            : $"0x{hwnd.ToInt64():X}";
    }

    private static string FormatWindowId(WindowId windowId)
    {
        return windowId.Value.ToString();
    }

    private static string GetWindowsAppSdkVersion()
    {
        return typeof(AppWindow)
            .Assembly
            .GetName()
            .Version?
            .ToString()
            ?? "Unknown";
    }

    private static bool IsPackaged()
    {
        try
        {
            _ = Package.Current;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string GetPackageName()
    {
        try
        {
            return Package.Current.Id.Name;
        }
        catch
        {
            return "Not available";
        }
    }

    private static string GetPackageFullName()
    {
        try
        {
            return Package.Current.Id.FullName;
        }
        catch
        {
            return "Not available";
        }
    }
}