using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using MicroserviceSongV5.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI document (/openapi/v1.json).
builder.Services.AddOpenApi();

// Validation of DataAnnotations on request DTOs, reported as ProblemDetails.
builder.Services.AddProblemDetails();
builder.Services.AddValidation();

// DbContext (scoped, one per request). The connection string comes from appsettings.json.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SongDb")
        ?? throw new InvalidOperationException("Connection string 'SongDb' is not configured.")));

// Dependency injection: endpoints depend on the interface, not on the implementation.
builder.Services.AddScoped<ISongRepository, SongRepository>();

var app = builder.Build();

// API documentation is only exposed in Development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongV5 v1"));
}

app.UseHttpsRedirection();

app.MapSongEndpoints();

app.Run();
