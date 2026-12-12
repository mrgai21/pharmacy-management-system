using Microsoft.Extensions.Options;
using Pharmacy.Application.Common.Abstractions;

namespace Pharmacy.Infrastructure.Storage;

/// <summary>
/// Stores documents under a root folder on local disk and returns the path relative to that root.
/// File names are generated, never taken from the upload, and every read is checked to stay inside
/// the root, so a crafted path cannot reach other files on the machine.
/// </summary>
public sealed class LocalFileStorage : IFileStorage
{
    private static readonly Dictionary<string, string> ContentTypesByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp",
        [".heic"] = "image/heic",
        [".pdf"] = "application/pdf"
    };

    private readonly string _rootPath;

    public LocalFileStorage(IOptions<FileStorageSettings> settings)
    {
        var configured = settings.Value.RootPath;
        _rootPath = Path.GetFullPath(Path.IsPathRooted(configured)
            ? configured
            : Path.Combine(Environment.CurrentDirectory, configured));

        Directory.CreateDirectory(_rootPath);
    }

    public async Task<StoredFile> SaveAsync(
        UploadedFile file,
        string folder,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);

        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension) || extension.Length > 10)
        {
            extension = ExtensionForContentType(file.ContentType);
        }

        var safeFolder = string.Join('/', folder
            .Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Select(segment => SanitiseSegment(segment)));

        var relativePath = $"{safeFolder}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = ResolveFullPath(relativePath);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using (var target = File.Create(fullPath))
        {
            await file.Content.CopyToAsync(target, cancellationToken);
        }

        var length = new FileInfo(fullPath).Length;

        return new StoredFile(relativePath, Path.GetFileName(relativePath), file.ContentType, length);
    }

    public Task<StoredFileContent?> OpenReadAsync(string relativePath, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return Task.FromResult<StoredFileContent?>(null);
        }

        string fullPath;

        try
        {
            fullPath = ResolveFullPath(relativePath);
        }
        catch (InvalidOperationException)
        {
            return Task.FromResult<StoredFileContent?>(null);
        }

        if (!File.Exists(fullPath))
        {
            return Task.FromResult<StoredFileContent?>(null);
        }

        var extension = Path.GetExtension(fullPath);
        var contentType = ContentTypesByExtension.GetValueOrDefault(extension, "application/octet-stream");

        Stream stream = File.OpenRead(fullPath);

        return Task.FromResult<StoredFileContent?>(
            new StoredFileContent(stream, contentType, Path.GetFileName(fullPath)));
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return Task.CompletedTask;
        }

        try
        {
            var fullPath = ResolveFullPath(relativePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        catch (InvalidOperationException)
        {
            // A path outside the root is never deleted.
        }

        return Task.CompletedTask;
    }

    private string ResolveFullPath(string relativePath)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath));

        if (!fullPath.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.Ordinal) &&
            !string.Equals(fullPath, _rootPath, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Resolved path escapes the storage root.");
        }

        return fullPath;
    }

    private static string SanitiseSegment(string segment)
    {
        var cleaned = new string(segment
            .Where(c => char.IsLetterOrDigit(c) || c is '-' or '_')
            .ToArray());

        return string.IsNullOrEmpty(cleaned) ? "files" : cleaned;
    }

    private static string ExtensionForContentType(string contentType) => contentType.ToLowerInvariant() switch
    {
        "image/png" => ".png",
        "image/webp" => ".webp",
        "image/heic" => ".heic",
        "application/pdf" => ".pdf",
        _ => ".jpg"
    };
}
