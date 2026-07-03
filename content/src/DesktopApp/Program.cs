using Avalonia;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Company.DesktopApp;

internal static class Program
{
    public static IHost AppHost { get; private set; } = null!;

    [STAThread]
    public static void Main(string[] args)
    {
        AppHost = CreateHostBuilder(args).Build();
        AppHost.Start();

        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            AppHost.Dispose();
        }
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace();
    }

    private static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration(
                (_, configuration) =>
                {
                    configuration.AddJsonFile(
                        "appsettings.json",
                        optional: false,
                        reloadOnChange: true
                    );
                    configuration.AddJsonFile(
                        "appsettings.Development.json",
                        optional: true,
                        reloadOnChange: true
                    );
                    configuration.AddEnvironmentVariables();
                }
            )
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.AddDebug();
            })
            .ConfigureServices(
                (context, services) => services.AddDesktopApp(context.Configuration)
            );
    }
}
