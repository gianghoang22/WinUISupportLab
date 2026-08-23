using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;
using Windows.ApplicationModel;
using WinUISupportLab.Models;

namespace WinUISupportLab.Services;

public sealed class RuntimeInfoService
{
    public RuntimeInfo GetRuntimeInfo()
    {
        var process = Process.GetCurrentProcess();

        return new RuntimeInfo
        {
            DotNetVersion =
                Environment.Version.ToString(),

            ProcessArchitecture =
                RuntimeInformation.ProcessArchitecture.ToString(),

            ProcessId =
                process.Id.ToString(),

            ProcessName =
                process.ProcessName,

            WindowsAppSdkVersion =
                typeof(AppWindow)
                    .Assembly
                    .GetName()
                    .Version?
                    .ToString()
                    ?? "Unknown",

            WindowsSdkVersion =
                GetWindowsSdkVersion(),

            IsPackaged =
                IsPackaged(),

            PackageName =
                GetPackageName(),

            PackageFullName =
                GetPackageFullName(),

            PackageFamilyName =
                GetPackageFamilyName(),

            PackageLocation =
                GetPackageLocation()
        };
    }

    private static string GetWindowsSdkVersion()
    {
        // The Windows SDK version used to build the application
        // is normally determined by the project/build environment.
        //
        // For this first lab, expose the target Windows contract
        // rather than attempting to infer the installed SDK.
        return
            "Target: 10.0.19041.0";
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

    private static string GetPackageFamilyName()
    {
        try
        {
            return Package.Current.Id.FamilyName;
        }
        catch
        {
            return "Not available";
        }
    }

    private static string GetPackageLocation()
    {
        try
        {
            return Package.Current.InstalledLocation.Path;
        }
        catch
        {
            return "Not available";
        }
    }
}