using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers and OpenAPI document (/openapi/v1.json).
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// DbContext (scoped, one per request). The connection string comes from appsettings.json.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SongDb")
        ?? throw new InvalidOperationException("Connection string 'SongDb' is not configured.")));

// Dependency injection: the controller depends on the interface, not on the implementation.
builder.Services.AddScoped<ISongRepository, SongRepository>();

var app = builder.Build();

// API documentation is only exposed in Development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongControllerV5 v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
