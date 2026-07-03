using Company.DesktopApp.Infrastructure.Configuration;
using Company.DesktopApp.Infrastructure.Persistence;
using Company.DesktopApp.Services;
using Company.DesktopApp.ViewModels;
using Company.DesktopApp.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Company.DesktopApp;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDesktopApp(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<ApplicationOptions>(
            configuration.GetSection(ApplicationOptions.SectionName)
        );

        services.AddSingleton<IAppDataPathProvider, AppDataPathProvider>();
        services.AddSingleton<IAppStorage, JsonFileAppStorage>();
        services.AddSingleton<IWelcomeMessageService, WelcomeMessageService>();

        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainWindow>();

        return services;
    }
}
