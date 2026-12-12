using Microsoft.Extensions.Options;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Infrastructure.Storage;
using Xunit;

namespace Pharmacy.Tests;

/// <summary>File storage keeps uploads inside its root and never serves a path that escapes it.</summary>
public sealed class LocalFileStorageTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "pharmacy-storage-tests", Guid.NewGuid().ToString("N"));

    private LocalFileStorage CreateStorage() =>
        new(Options.Create(new FileStorageSettings { RootPath = _root }));

    [Fact]
    public async Task Saves_a_file_and_reads_it_back()
    {
        var storage = CreateStorage();

        await using var content = new MemoryStream([1, 2, 3, 4]);

        var stored = await storage.SaveAsync(
            new UploadedFile(content, "roshita.PNG", "image/png", content.Length),
            "prescriptions/2026/12",
            CancellationToken.None);

        Assert.StartsWith("prescriptions/2026/12/", stored.RelativePath);
        Assert.EndsWith(".png", stored.RelativePath);

        var read = await storage.OpenReadAsync(stored.RelativePath, CancellationToken.None);

        Assert.NotNull(read);
        Assert.Equal("image/png", read!.ContentType);
        await using var _ = read.Content;
        Assert.Equal(4, read.Content.Length);
    }

    [Fact]
    public async Task A_path_outside_the_root_is_not_read()
    {
        var storage = CreateStorage();

        Assert.Null(await storage.OpenReadAsync("../outside.txt", CancellationToken.None));
        Assert.Null(await storage.OpenReadAsync("/etc/passwd", CancellationToken.None));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
