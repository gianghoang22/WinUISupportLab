namespace WinUISupportLab.Models;

public sealed class PlatformInfo
{
    public string ApplicationName { get; init; } = string.Empty;
    public string Architecture { get; init; } = string.Empty;

    public string DotNetVersion { get; init; } = string.Empty;

    public string WindowsVersion { get; init; } = string.Empty;
    public string WindowsBuild { get; init; } = string.Empty;

    public string WindowsAppSdkVersion { get; init; } = string.Empty;

    public bool IsPackaged { get; init; }
    public string PackageName { get; init; } = string.Empty;
    public string PackageFullName { get; init; } = string.Empty;

    public string Hwnd { get; init; } = string.Empty;

    // Windowing
    public string WindowId { get; init; } = string.Empty;
    public string AppWindowId { get; init; } = string.Empty;

    public string Position { get; init; } = string.Empty;
    public string Size { get; init; } = string.Empty;
    public string Presenter { get; init; } = string.Empty;
}