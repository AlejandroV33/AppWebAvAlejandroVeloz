using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

// [ApiController] validates the request DTOs automatically and returns 400 ProblemDetails.
// The repository is received through the constructor (dependency injection).
[ApiController]
[Route("api/songs")]
public class SongsController(ISongRepository repository) : ControllerBase
{
    // GET /api/songs
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SongResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var songs = await repository.GetAllAsync(cancellationToken);
        return Ok(songs.Select(SongResponse.FromEntity));
    }

    // GET /api/songs/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SongResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var song = await repository.GetByIdAsync(id, cancellationToken);
        return song is null ? NotFound() : Ok(SongResponse.FromEntity(song));
    }

    // POST /api/songs -> 201 with a Location header pointing to GetById.
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SongResponse>> Create(SongRequest request, CancellationToken cancellationToken)
    {
        var song = await repository.AddAsync(request.ToEntity(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = song.IdSong }, SongResponse.FromEntity(song));
    }

    // PUT /api/songs/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, SongRequest request, CancellationToken cancellationToken)
    {
        var updated = await repository.UpdateAsync(id, request.ToEntity(), cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    // DELETE /api/songs/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
