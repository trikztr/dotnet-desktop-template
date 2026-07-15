using Company.DesktopApp.Infrastructure.Persistence;
using Xunit;

namespace Company.DesktopApp.Tests;

public sealed class JsonFileAppStorageTests : IDisposable
{
    private readonly string testDirectory = Path.Combine(
        Path.GetTempPath(),
        Guid.NewGuid().ToString("N")
    );

    [Fact]
    public async Task WriteJsonAsync_ThenReadJsonAsync_RoundTripsValue()
    {
        var storage = CreateStorage();
        var value = new SampleValue("Ada", 42);

        await storage.WriteJsonAsync("state/sample.json", value);

        var result = await storage.ReadJsonAsync<SampleValue>("state/sample.json");

        Assert.Equal(value, result);
    }

    [Fact]
    public async Task ReadJsonAsync_WhenFileDoesNotExist_ReturnsDefault()
    {
        var storage = CreateStorage();

        var result = await storage.ReadJsonAsync<SampleValue>("missing.json");

        Assert.Null(result);
    }

    [Fact]
    public async Task WriteJsonAsync_WhenPathEscapesRoot_Throws()
    {
        var storage = CreateStorage();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            storage.WriteJsonAsync("../outside.json", new SampleValue("Ada", 42))
        );
    }

    [Fact]
    public async Task WriteJsonAsync_WhenSiblingNameStartsWithRootName_Throws()
    {
        var storage = CreateStorage();
        var siblingName = $"{Path.GetFileName(testDirectory)}Backup";
        var relativePath = Path.Combine("..", siblingName, "outside.json");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            storage.WriteJsonAsync(relativePath, new SampleValue("Ada", 42))
        );
    }

    public void Dispose()
    {
        if (Directory.Exists(testDirectory))
        {
            Directory.Delete(testDirectory, recursive: true);
        }
    }

    private JsonFileAppStorage CreateStorage()
    {
        return new JsonFileAppStorage(new TestAppDataPathProvider(testDirectory));
    }

    private sealed record SampleValue(string Name, int Count);
}
