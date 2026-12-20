using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// The connection string is read from appsettings.Development.json (ConnectionStrings:SongDb).
var connectionString = builder.Configuration.GetConnectionString("SongDb")
    ?? throw new InvalidOperationException(
        "Connection string 'SongDb' was not found. Run with ASPNETCORE_ENVIRONMENT=Development.");

// DbContext registered in DI; one instance per request.
builder.Services.AddDbContext<SongDbContext>(options => options.UseSqlServer(connectionString));

// Repository abstraction injected into SongsController's constructor (scoped per request).
builder.Services.AddScoped<ISongRepository, SongRepository>();

// Enables attribute-routed controllers (SongsController).
builder.Services.AddControllers();

// Swashbuckle documents the controller actions and serves Swagger UI in Development.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongControllerV5",
        Version = "v1",
        Description = "Controller-based CRUD API for the existing TBL_SONG table."
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Maps attribute-routed controller actions such as [HttpGet] in SongsController.
app.MapControllers();

app.Run();
