namespace PIPECAD.Domain.Interfaces;

/// <summary>
/// Azure Blob Storage service interface
/// </summary>
public interface IBlobStorageService
{
    /// <summary>
    /// Upload a file to blob storage
    /// </summary>
    /// <param name="containerName">Container name</param>
    /// <param name="blobName">Blob name (path)</param>
    /// <param name="content">File content stream</param>
    /// <param name="contentType">MIME content type</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The blob URL</returns>
    Task<string> UploadAsync(string containerName, string blobName, Stream content, string contentType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Download a file from blob storage
    /// </summary>
    /// <param name="containerName">Container name</param>
    /// <param name="blobName">Blob name (path)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>File content stream</returns>
    Task<Stream> DownloadAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a file from blob storage
    /// </summary>
    /// <param name="containerName">Container name</param>
    /// <param name="blobName">Blob name (path)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task DeleteAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if a blob exists
    /// </summary>
    /// <param name="containerName">Container name</param>
    /// <param name="blobName">Blob name (path)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<bool> ExistsAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Generate a SAS URL for secure access
    /// </summary>
    /// <param name="containerName">Container name</param>
    /// <param name="blobName">Blob name (path)</param>
    /// <param name="expiresIn">Expiration time</param>
    /// <returns>SAS URL</returns>
    string GenerateSasUrl(string containerName, string blobName, TimeSpan expiresIn);
}
