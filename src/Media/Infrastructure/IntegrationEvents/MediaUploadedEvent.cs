namespace Media.Infrastructure.IntegrationEvents;

public record MediaUploadedEvent(string FileName, Uri Url, string CatalogId, DateTime OccurredOn);
