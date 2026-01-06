using Media.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Media.Services;

public class TokenService : ITokenService
{
    private readonly MediaDbContext _dbContext;
    private readonly string _baseUrl;

    public TokenService(MediaDbContext dbContext, IOptions<MediaOptions> options)
    {
        _dbContext = dbContext;
        _baseUrl = options.Value.BaseUrl;
    }

    public async Task<UrlToken> GenerateTokenAsync(
        string bucketName,
        string objectName,
        string contentType,
        int expirationMinutes = 10)
    {
        var token = new UrlToken
        {
            BucketName = bucketName,
            ObjectName = objectName,
            ContentType = contentType,
            ExpireOn = DateTime.UtcNow.AddMinutes(expirationMinutes),
            Id = Guid.NewGuid()
        };

        _dbContext.Tokens.Add(token);
        await _dbContext.SaveChangesAsync();

        return token;
    }

    public Uri GenerateUrl(Guid tokenId)
    {
        return new Uri($"{_baseUrl}/{tokenId}");
    }

    public async Task<UrlToken?> ValidateAndIncrementTokenAsync(Guid tokenId, CancellationToken cancellationToken = default)
    {
        var token = await _dbContext.Tokens
            .FirstOrDefaultAsync(x => x.Id == tokenId && x.ExpireOn >= DateTime.UtcNow, cancellationToken);

        if (token is null)
        {
            return null;
        }

        token.CountAccess++;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return token;
    }
}
