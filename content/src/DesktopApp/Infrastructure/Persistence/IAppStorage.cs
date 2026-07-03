namespace Company.DesktopApp.Infrastructure.Persistence;

public interface IAppStorage
{
    Task<T?> ReadJsonAsync<T>(string relativePath, CancellationToken cancellationToken = default);

    Task WriteJsonAsync<T>(
        string relativePath,
        T value,
        CancellationToken cancellationToken = default
    );
}
