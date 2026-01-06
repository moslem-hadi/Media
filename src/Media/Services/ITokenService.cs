using Media.Infrastructure;

namespace Media.Services;

public interface ITokenService
{
    Task<UrlToken> GenerateTokenAsync(
        string bucketName,
        string objectName,
        string contentType,
        int expirationMinutes = 10);

    Uri GenerateUrl(Guid tokenId);

    Task<UrlToken?> ValidateAndIncrementTokenAsync(Guid tokenId, CancellationToken cancellationToken = default);
}
