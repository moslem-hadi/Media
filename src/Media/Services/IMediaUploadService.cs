using Media.Infrastructure;

namespace Media.Services;

public record MediaUploadResult(Uri Url, Guid TokenId);

public interface IMediaUploadService
{
    Task<MediaUploadResult> UploadMediaAsync(
        UploadMediaRequest request,
        CancellationToken cancellationToken = default);
}
