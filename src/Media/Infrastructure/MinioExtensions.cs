using Microsoft.Extensions.Options;
using Minio;

namespace Media.Infrastructure;

public static class MinioExtensions
{
    public static void AddMinioStorage(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<MinioOptions>(
            builder.Configuration.GetSection(MinioOptions.SectionName));

        builder.Services.AddMinio(configureClient =>
        {
            var serviceProvider = builder.Services.BuildServiceProvider();
            var options = serviceProvider.GetRequiredService<IOptions<MinioOptions>>().Value;

            configureClient
                .WithEndpoint(options.Endpoint)
                .WithCredentials(options.AccessKey, options.SecretKey)
                .WithSSL(options.UseSSL);
        });
    }
}
