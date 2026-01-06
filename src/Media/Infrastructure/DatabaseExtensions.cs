using Microsoft.EntityFrameworkCore;

namespace Media.Infrastructure;

public static class DatabaseExtensions
{
    public static void AddDatabase(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<MediaDbContext>(configure =>
        {
            configure.UseInMemoryDatabase("MediaDb");
        });
    }
}
