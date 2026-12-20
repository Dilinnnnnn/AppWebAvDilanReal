using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// The connection string is read from appsettings.Development.json (ConnectionStrings:SongDb).
var connectionString = builder.Configuration.GetConnectionString("SongDb")
    ?? throw new InvalidOperationException(
        "Connection string 'SongDb' was not found. Run with ASPNETCORE_ENVIRONMENT=Development.");

// DbContext is registered in DI and injected into the endpoint handlers per request.
builder.Services.AddDbContext<SongDbContext>(options => options.UseSqlServer(connectionString));

// Swashbuckle generates the OpenAPI document and serves Swagger UI in Development.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongV5",
        Version = "v1",
        Description = "Minimal CRUD API for the existing TBL_SONG table."
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapSongEndpoints();

app.Run();
