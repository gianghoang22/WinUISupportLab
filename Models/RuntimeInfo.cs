namespace WinUISupportLab.Models;

public sealed class RuntimeInfo
{
    public string DotNetVersion { get; init; } = string.Empty;

    public string ProcessArchitecture { get; init; } = string.Empty;

    public string ProcessId { get; init; } = string.Empty;

    public string ProcessName { get; init; } = string.Empty;

    public string WindowsAppSdkVersion { get; init; } = string.Empty;

    public string WindowsSdkVersion { get; init; } = string.Empty;

    public bool IsPackaged { get; init; }

    public string PackageName { get; init; } = string.Empty;

    public string PackageFullName { get; init; } = string.Empty;

    public string PackageFamilyName { get; init; } = string.Empty;

    public string PackageLocation { get; init; } = string.Empty;
}