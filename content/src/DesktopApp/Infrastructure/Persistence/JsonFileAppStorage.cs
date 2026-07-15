using System.Text.Json;

namespace Company.DesktopApp.Infrastructure.Persistence;

public sealed class JsonFileAppStorage : IAppStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new(
        JsonSerializerDefaults.Web
    )
    {
        WriteIndented = true,
    };

    private readonly IAppDataPathProvider appDataPathProvider;

    public JsonFileAppStorage(IAppDataPathProvider appDataPathProvider)
    {
        this.appDataPathProvider = appDataPathProvider;
    }

    public async Task<T?> ReadJsonAsync<T>(
        string relativePath,
        CancellationToken cancellationToken = default
    )
    {
        var path = GetSafePath(relativePath);

        if (!File.Exists(path))
        {
            return default;
        }

        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<T>(
            stream,
            SerializerOptions,
            cancellationToken
        );
    }

    public async Task WriteJsonAsync<T>(
        string relativePath,
        T value,
        CancellationToken cancellationToken = default
    )
    {
        var path = GetSafePath(relativePath);
        var directory = Path.GetDirectoryName(path);

        if (string.IsNullOrWhiteSpace(directory))
        {
            throw new InvalidOperationException(
                $"Could not resolve directory for '{relativePath}'."
            );
        }

        Directory.CreateDirectory(directory);

        var temporaryPath = Path.Combine(
            directory,
            $"{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp"
        );

        try
        {
            await using (var stream = File.Create(temporaryPath))
            {
                await JsonSerializer.SerializeAsync(
                    stream,
                    value,
                    SerializerOptions,
                    cancellationToken
                );
            }

            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private string GetSafePath(string relativePath)
    {
        if (Path.IsPathRooted(relativePath))
        {
            throw new ArgumentException("Path must be relative.", nameof(relativePath));
        }

        var root = Path.GetFullPath(appDataPathProvider.AppDataDirectory);
        var path = Path.GetFullPath(Path.Combine(root, relativePath));
        var relativeToRoot = Path.GetRelativePath(root, path);

        if (
            relativeToRoot.Equals("..", StringComparison.Ordinal)
            || relativeToRoot.StartsWith(
                $"..{Path.DirectorySeparatorChar}",
                StringComparison.Ordinal
            )
            || Path.IsPathRooted(relativeToRoot)
        )
        {
            throw new ArgumentException(
                "Path must stay inside the app data directory.",
                nameof(relativePath)
            );
        }

        return path;
    }
}
