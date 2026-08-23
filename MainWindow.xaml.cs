using Microsoft.UI.Xaml;
using WinUISupportLab.Services;
using Microsoft.UI.Windowing;
using Windows.Graphics;
using WinUISupportLab.Models;

namespace WinUISupportLab;

public sealed partial class MainWindow : Window
{
    private readonly PlatformInfoService _platformInfoService;
    private readonly WindowService _windowService;
    private readonly RuntimeInfoService _runtimeInfoService;
    private readonly DeploymentInspector _deploymentInspector;

    public MainWindow()
    {
        InitializeComponent();

        _platformInfoService = new PlatformInfoService();

        _windowService = new WindowService(this);

        _runtimeInfoService = new RuntimeInfoService();

        _deploymentInspector = new DeploymentInspector();

        LoadPlatformInformation();
    }

    private void LoadPlatformInformation()
    {
        var info = _platformInfoService.GetPlatformInfo(this);

        ApplicationNameTextBlock.Text =
            $"Application: {info.ApplicationName}";

        ArchitectureTextBlock.Text =
            $"Architecture: {info.Architecture}";

        DotNetVersionTextBlock.Text =
            $".NET: {info.DotNetVersion}";

        WindowsVersionTextBlock.Text =
            $"Windows Version: {info.WindowsVersion}";

        WindowsBuildTextBlock.Text =
            $"Windows Build: {info.WindowsBuild}";

        WindowsAppSdkVersionTextBlock.Text =
            $"Windows App SDK: {info.WindowsAppSdkVersion}";

        PackagingTextBlock.Text =
            $"Packaged: {info.IsPackaged}";

        PackageNameTextBlock.Text =
            $"Package Name: {info.PackageName}";

        PackageFullNameTextBlock.Text =
            $"Package Full Name: {info.PackageFullName}";

        HwndTextBlock.Text =
            $"HWND: {info.Hwnd}";

        WindowIdTextBlock.Text =
            $"WindowId: {info.WindowId}";

        AppWindowIdTextBlock.Text =
            $"AppWindow.Id: {info.AppWindowId}";

        PositionTextBlock.Text =
            $"Position: {info.Position}";

        SizeTextBlock.Text =
            $"Size: {info.Size}";

        PresenterTextBlock.Text =
            $"Presenter: {info.Presenter}";
    }

    private void ResizeButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        _windowService.Resize(1000, 700);

        LoadPlatformInformation();
        LoadRuntimeInformation();
        LoadDeploymentInformation();
    }

    private void MoveButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        _windowService.Move(100, 100);

        LoadPlatformInformation();
    }

    private void CenterWindow()
    {
        var displayArea =
            DisplayArea.GetFromWindowId(
                _windowService.AppWindow.Id,
                DisplayAreaFallback.Nearest);

        var workArea = displayArea.WorkArea;

        var windowSize =
            _windowService.AppWindow.Size;

        var x =
            workArea.X +
            (workArea.Width - windowSize.Width) / 2;

        var y =
            workArea.Y +
            (workArea.Height - windowSize.Height) / 2;

        _windowService.Move(x, y);
    }

    private void CenterButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        CenterWindow();

        LoadPlatformInformation();
    }

    private void RefreshButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        LoadPlatformInformation();
        LoadRuntimeInformation();
        LoadDeploymentInformation();
    }

    private void OverlappedButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        _windowService.SetOverlapped();

        LoadPlatformInformation();
    }

    private void FullScreenButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        _windowService.SetFullScreen();

        LoadPlatformInformation();
    }

    private void CompactOverlayButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        _windowService.SetCompactOverlay();

        LoadPlatformInformation();
    }

    private void LoadRuntimeInformation()
    {
        var info = _runtimeInfoService.GetRuntimeInfo();

        RuntimeDotNetTextBlock.Text =
            $".NET: {info.DotNetVersion}";

        RuntimeArchitectureTextBlock.Text =
            $"Architecture: {info.ProcessArchitecture}";

        RuntimeProcessIdTextBlock.Text =
            $"Process ID: {info.ProcessId}";

        RuntimeProcessNameTextBlock.Text =
            $"Process: {info.ProcessName}";

        RuntimeAppSdkTextBlock.Text =
            $"Windows App SDK: {info.WindowsAppSdkVersion}";

        RuntimeWindowsSdkTextBlock.Text =
            $"Windows SDK: {info.WindowsSdkVersion}";

        RuntimePackagedTextBlock.Text =
            $"Packaged: {info.IsPackaged}";

        RuntimePackageNameTextBlock.Text =
            $"Package Name: {info.PackageName}";

        RuntimePackageFullNameTextBlock.Text =
            $"Package Full Name: {info.PackageFullName}";

        RuntimePackageFamilyNameTextBlock.Text =
            $"Package Family Name: {info.PackageFamilyName}";

        RuntimePackageLocationTextBlock.Text =
            $"Package Location: {info.PackageLocation}";
    }

    private void RefreshRuntimeButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        LoadRuntimeInformation();
    }

    private void LoadDeploymentInformation()
    {
        var info = _deploymentInspector.GetDeploymentInfo();

        DeploymentModelTextBlock.Text =
            $"Deployment Model: {info.DeploymentModel}";

        PackageIdentityTextBlock.Text =
            $"Package Identity: {(info.HasPackageIdentity ? "Available" : "Not Available")}";

        DeploymentPackageNameTextBlock.Text =
            $"Package Name: {info.PackageName}";

        DeploymentPackageFullNameTextBlock.Text =
            $"Package Full Name: {info.PackageFullName}";

        DeploymentPackageFamilyNameTextBlock.Text =
            $"Package Family Name: {info.PackageFamilyName}";

        DeploymentPackageLocationTextBlock.Text =
            $"Package Location: {info.PackageLocation}";

        DeploymentExecutablePathTextBlock.Text =
            $"Executable Path: {info.ExecutablePath}";

        DeploymentArchitectureTextBlock.Text =
            $"Process Architecture: {info.ProcessArchitecture}";

        DeploymentAppSdkVersionTextBlock.Text =
            $"Windows App SDK Assembly: {info.WindowsAppSdkAssemblyVersion}";

        DeploymentStatusTextBlock.Text =
            $"Status: {info.DiagnosticStatus}";

        DeploymentMessageTextBlock.Text =
            info.DiagnosticMessage;
    }

    private void RefreshDeploymentButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        LoadDeploymentInformation();
    }
}