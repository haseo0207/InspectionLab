using System.Windows;
using InspectionLab.App.Services;
using InspectionLab.Core.Imaging;
using Microsoft.Extensions.DependencyInjection;

namespace InspectionLab.App;

public partial class App : Application
{
    private ServiceProvider? _services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _services = ConfigureServices();
        _services.GetRequiredService<MainWindow>().Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // 컨테이너가 만든 IDisposable 서비스도 함께 해제된다.
        _services?.Dispose();
        base.OnExit(e);
    }

    private static ServiceProvider ConfigureServices()
    {
        ServiceCollection services = new();
        services.AddSingleton<IImageLoader, OpenCvImageLoader>();
        services.AddSingleton<IImageSession, ImageSession>();
        services.AddSingleton<IImageService, ImageService>();
        services.AddSingleton<IFileDialogService, FileDialogService>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainWindow>();

        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
    }
}
