using MassTransit;
using Media.Infrastructure.IntegrationEvents;

namespace Media.Services;

public class MediaUploadService : IMediaUploadService
{
    private readonly IMediaStorageService _storageService;
    private readonly ITokenService _tokenService;
    private readonly IPublishEndpoint _publisher;

    public MediaUploadService(
        IMediaStorageService storageService,
        ITokenService tokenService,
        IPublishEndpoint publisher)
    {
        _storageService = storageService;
        _tokenService = tokenService;
        _publisher = publisher;
    }

    public async Task<MediaUploadResult> UploadMediaAsync(
        UploadMediaRequest request,
        CancellationToken cancellationToken = default)
    {
        // Upload file to storage
        await _storageService.UploadFileAsync(
            request.BucketName, 
            request.FileName, 
            request.ContentType, 
            request.FileStream, 
            request.FileSize, 
            cancellationToken);

        // Generate access token
        var token = await _tokenService.GenerateTokenAsync(
            request.BucketName,
            request.FileName,
            request.ContentType);

        // Generate URL
        var url = _tokenService.GenerateUrl(token.Id);

        // Publish integration event
        await _publisher.Publish(
            new MediaUploadedEvent(request.FileName, url, request.CatalogId, DateTime.UtcNow),
            context =>
            {
                context.Headers.Set("BucketName", request.BucketName);
                context.Headers.Set("ContentType", request.ContentType);
            },
            cancellationToken);

        return new MediaUploadResult(url, token.Id);
    }
}
