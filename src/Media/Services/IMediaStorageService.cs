namespace Media.Services;

public interface IMediaStorageService
{
    Task UploadFileAsync(string bucketName, string fileName, string contentType, Stream fileStream, long fileSize, CancellationToken cancellationToken = default);
    
    Task<Stream> DownloadFileAsync(string bucketName, string objectName, CancellationToken cancellationToken = default);
}
