using Company.DesktopApp.Infrastructure.Persistence;

namespace Company.DesktopApp.Tests;

internal sealed class TestAppDataPathProvider : IAppDataPathProvider
{
    public TestAppDataPathProvider(string appDataDirectory)
    {
        AppDataDirectory = appDataDirectory;
    }

    public string AppDataDirectory { get; }
}
