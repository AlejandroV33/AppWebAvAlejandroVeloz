using MicroserviceSongV5.DTOs;
using MicroserviceSongV5.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MicroserviceSongV5.Endpoints;

public static class SongEndpoints
{
    private const string GetByIdRoute = "GetSongById";

    // All song routes share the /api/songs prefix. Request bodies are validated
    // automatically (see AddValidation in Program.cs) before a handler runs.
    public static IEndpointRouteBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/songs").WithTags("Songs");

        group.MapGet("/", GetAllAsync);
        group.MapGet("/{id:int}", GetByIdAsync).WithName(GetByIdRoute);
        group.MapPost("/", CreateAsync).ProducesValidationProblem();
        group.MapPut("/{id:int}", UpdateAsync).ProducesValidationProblem();
        group.MapDelete("/{id:int}", DeleteAsync);

        return app;
    }

    // ISongRepository is injected from DI; CancellationToken is bound to the request abort signal.
    private static async Task<Ok<IEnumerable<SongResponse>>> GetAllAsync(
        ISongRepository repository, CancellationToken cancellationToken)
    {
        var songs = await repository.GetAllAsync(cancellationToken);
        return TypedResults.Ok(songs.Select(SongResponse.FromEntity));
    }

    private static async Task<Results<Ok<SongResponse>, NotFound>> GetByIdAsync(
        int id, ISongRepository repository, CancellationToken cancellationToken)
    {
        var song = await repository.GetByIdAsync(id, cancellationToken);
        return song is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(SongResponse.FromEntity(song));
    }

    // 201 with a Location header pointing to GET /api/songs/{id}.
    private static async Task<CreatedAtRoute<SongResponse>> CreateAsync(
        SongRequest request, ISongRepository repository, CancellationToken cancellationToken)
    {
        var song = await repository.AddAsync(request.ToEntity(), cancellationToken);
        return TypedResults.CreatedAtRoute(SongResponse.FromEntity(song), GetByIdRoute, new { id = song.IdSong });
    }

    private static async Task<Results<NoContent, NotFound>> UpdateAsync(
        int id, SongRequest request, ISongRepository repository, CancellationToken cancellationToken)
    {
        var updated = await repository.UpdateAsync(id, request.ToEntity(), cancellationToken);
        return updated ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(
        int id, ISongRepository repository, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }
}
