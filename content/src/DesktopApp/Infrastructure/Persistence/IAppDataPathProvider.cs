namespace Company.DesktopApp.Infrastructure.Persistence;

public interface IAppDataPathProvider
{
    string AppDataDirectory { get; }
}
