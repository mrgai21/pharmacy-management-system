namespace Pharmacy.Application.Common.Abstractions;

/// <summary>A file handed to the application layer, independent of how it arrived (HTTP upload today).</summary>
public sealed record UploadedFile(Stream Content, string FileName, string ContentType, long Length);

/// <summary>Where a stored file went, as recorded in the database.</summary>
public sealed record StoredFile(string RelativePath, string FileName, string ContentType, long Length);

/// <summary>A stored file opened for reading.</summary>
public sealed record StoredFileContent(Stream Content, string ContentType, string FileName);

/// <summary>
/// File storage for documents the database must not hold: prescription images and identity card
/// images today, anything else later. Only the returned path is stored in the database, so the
/// implementation can move from local disk to a cloud bucket without a schema change.
/// </summary>
public interface IFileStorage
{
    Task<StoredFile> SaveAsync(UploadedFile file, string folder, CancellationToken cancellationToken);

    Task<StoredFileContent?> OpenReadAsync(string relativePath, CancellationToken cancellationToken);

    Task DeleteAsync(string relativePath, CancellationToken cancellationToken);
}
