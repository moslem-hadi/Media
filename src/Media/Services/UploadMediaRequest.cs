namespace Media.Services;

public record UploadMediaRequest(
    string BucketName,
    string CatalogId,
    string FileName,
    string ContentType,
    Stream FileStream,
    long FileSize);
