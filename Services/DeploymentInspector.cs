using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Windows.ApplicationModel;
using WinUISupportLab.Models;

namespace WinUISupportLab.Services;

public sealed class DeploymentInspector
{
    public DeploymentInfo GetDeploymentInfo()
    {
        var packageInfo = TryGetPackageInfo();

        var deploymentModel =
            packageInfo.HasPackageIdentity
                ? "Packaged"
                : "Unpackaged";

        var diagnosticStatus =
            packageInfo.HasPackageIdentity
                ? "Valid"
                : "No Package Identity";

        var diagnosticMessage =
            packageInfo.HasPackageIdentity
                ? "The current process has MSIX package identity."
                : "The current process does not have MSIX package identity.";

        return new DeploymentInfo
        {
            HasPackageIdentity = packageInfo.HasPackageIdentity,

            DeploymentModel = deploymentModel,

            PackageName = packageInfo.PackageName,

            PackageFullName = packageInfo.PackageFullName,

            PackageFamilyName = packageInfo.PackageFamilyName,

            PackageLocation = packageInfo.PackageLocation,

            ExecutablePath =
                Environment.ProcessPath
                ?? "Unknown",

            ProcessArchitecture =
                RuntimeInformation.ProcessArchitecture.ToString(),

            WindowsAppSdkAssemblyVersion =
                GetWindowsAppSdkAssemblyVersion(),

            DiagnosticStatus =
                diagnosticStatus,

            DiagnosticMessage =
                diagnosticMessage
        };
    }

    private static (
        bool HasPackageIdentity,
        string PackageName,
        string PackageFullName,
        string PackageFamilyName,
        string PackageLocation
        ) TryGetPackageInfo()
    {
        try
        {
            var package = Package.Current;

            return (
                true,
                package.Id.Name,
                package.Id.FullName,
                package.Id.FamilyName,
                package.InstalledLocation.Path
            );
        }
        catch
        {
            return (
                false,
                "N/A",
                "N/A",
                "N/A",
                "N/A"
            );
        }
    }

    private static string GetWindowsAppSdkAssemblyVersion()
    {
        try
        {
            var assembly = Assembly.Load(
                "Microsoft.WindowsAppSDK");

            return assembly
                .GetName()
                .Version?
                .ToString()
                ?? "Unknown";
        }
        catch
        {
            return "Unknown";
        }
    }
}