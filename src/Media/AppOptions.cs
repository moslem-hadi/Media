namespace Media;

public class AppOptions
{
}


public sealed class MediaOptions
{
    public const string SectionName = "MediaOptions";

    public required string BaseUrl { get; set; }
}


public sealed class MinioOptions
{
    public const string SectionName = "MinioStorage";

    public required string Endpoint { get; set; }
    public required string AccessKey { get; set; }
    public required string SecretKey { get; set; }
    public bool UseSSL { get; set; } = false;
}


public sealed class BrokerOptions
{
    public const string SectionName = "BrokerOptions";

    public required string Host { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
}
