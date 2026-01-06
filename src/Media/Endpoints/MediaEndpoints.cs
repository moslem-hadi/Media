using Media.Services;
using Microsoft.AspNetCore.Mvc;

namespace Media.Endpoints;

public static class MediaEndpoints
{
    public static void MapMediaEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{bucket_name}/{catalog_id}", UploadMediaAsync)
            .DisableAntiforgery();

        app.MapGet("/{token:guid:required}", GetMediaAsync);
    }

    private static async Task<IResult> UploadMediaAsync(
        [FromRoute(Name = "bucket_name")] string bucketName,
        [FromRoute(Name = "catalog_id")] string catalogId,
        IFormFile file,
        IMediaUploadService uploadService,
        CancellationToken cancellationToken)
    {
        try
        {
            var request = new UploadMediaRequest(
                bucketName,
                catalogId,
                file.FileName,
                file.ContentType,
                file.OpenReadStream(),
                file.Length);

            var result = await uploadService.UploadMediaAsync(request, cancellationToken);

            return Results.Ok(new { tokenId = result.TokenId, url = result.Url.ToString() });
        }
        catch (Exception ex)
        {
            return Results.Problem(
                title: "Failed to upload media",
                detail: ex.Message,
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    private static async Task<IResult> GetMediaAsync(
        Guid token,
        ITokenService tokenService,
        IMediaStorageService storageService,
        CancellationToken cancellationToken)
    {
        var urlToken = await tokenService.ValidateAndIncrementTokenAsync(token, cancellationToken);

        if (urlToken is null)
        {
            return Results.NotFound(new { Message = "Token not found or expired" });
        }

        var fileStream = await storageService.DownloadFileAsync(
            urlToken.BucketName,
            urlToken.ObjectName,
            cancellationToken);

        return Results.Stream(fileStream, urlToken.ContentType);
    }
}
