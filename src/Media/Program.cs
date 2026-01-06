using Media;
using Media.Endpoints;
using Media.Infrastructure;
using Media.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<MediaOptions>(builder.Configuration.GetSection(MediaOptions.SectionName));

builder.AddDatabase();
builder.AddMinioStorage();
builder.BrokerConfiure();

// Register services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IMediaStorageService, MediaStorageService>();
builder.Services.AddScoped<IMediaUploadService, MediaUploadService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapMediaEndpoints();

app.Run();
