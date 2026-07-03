using Company.DesktopApp.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace Company.DesktopApp.Infrastructure.Persistence;

public sealed class AppDataPathProvider : IAppDataPathProvider
{
    public AppDataPathProvider(IOptions<ApplicationOptions> options)
    {
        var folderName = options.Value.DataFolderName;
        var appDataRoot = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        AppDataDirectory = Path.Combine(appDataRoot, folderName);
    }

    public string AppDataDirectory { get; }
}
