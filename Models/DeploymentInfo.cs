namespace WinUISupportLab.Models;

public sealed class DeploymentInfo
{
    public bool HasPackageIdentity { get; init; }

    public string DeploymentModel { get; init; } = "Unknown";

    public string PackageName { get; init; } = "N/A";

    public string PackageFullName { get; init; } = "N/A";

    public string PackageFamilyName { get; init; } = "N/A";

    public string PackageLocation { get; init; } = "N/A";

    public string ExecutablePath { get; init; } = "N/A";

    public string ProcessArchitecture { get; init; } = "Unknown";

    public string WindowsAppSdkAssemblyVersion { get; init; } = "Unknown";

    public string DiagnosticStatus { get; init; } = "Unknown";

    public string DiagnosticMessage { get; init; } = string.Empty;
}