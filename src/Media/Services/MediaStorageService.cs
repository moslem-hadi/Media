using Minio;
using Minio.DataModel.Args;

namespace Media.Services;

public class MediaStorageService : IMediaStorageService
{
    private readonly IMinioClient _minioClient;

    public MediaStorageService(IMinioClient minioClient)
    {
        _minioClient = minioClient;
    }

    public async Task UploadFileAsync(
        string bucketName, 
        string fileName, 
        string contentType, 
        Stream fileStream, 
        long fileSize, 
        CancellationToken cancellationToken = default)
    {
        var putObjectArgs = new PutObjectArgs()
            .WithBucket(bucketName)
            .WithObject(fileName)
            .WithContentType(contentType)
            .WithStreamData(fileStream)
            .WithObjectSize(fileSize);

        await _minioClient.PutObjectAsync(putObjectArgs, cancellationToken);
    }

    public async Task<Stream> DownloadFileAsync(
        string bucketName, 
        string objectName, 
        CancellationToken cancellationToken = default)
    {
        var memoryStream = new MemoryStream();
        
        var getObjectArgs = new GetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName)
            .WithCallbackStream(async (stream, ct) =>
            {
                await stream.CopyToAsync(memoryStream, ct);
            });

        await _minioClient.GetObjectAsync(getObjectArgs, cancellationToken);
        
        memoryStream.Position = 0;
        return memoryStream;
    }
}
