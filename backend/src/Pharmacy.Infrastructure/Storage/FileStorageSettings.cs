namespace Pharmacy.Infrastructure.Storage;

/// <summary>
/// Where uploaded documents are kept. Local disk for now; swapping in a cloud bucket means a new
/// IFileStorage implementation, not a change to the database or the application layer.
/// </summary>
public sealed class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    /// <summary>Root folder. A relative path is resolved against the process working directory.</summary>
    public string RootPath { get; set; } = "App_Data/uploads";

    public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024;
}
