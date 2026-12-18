using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Repositories;

public class SongRepository(SongDbContext context) : ISongRepository
{
    // AsNoTracking: read-only queries do not need change tracking.
    public async Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Songs
            .AsNoTracking()
            .OrderBy(s => s.IdSong)
            .ToListAsync(cancellationToken);

    public Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.IdSong == id, cancellationToken);

    public async Task<Song> AddAsync(Song song, CancellationToken cancellationToken)
    {
        context.Songs.Add(song);
        await context.SaveChangesAsync(cancellationToken);
        return song; // IdSong is now populated by the database.
    }

    // ExecuteUpdate/ExecuteDelete run a single SQL statement and report the affected rows.
    public async Task<bool> UpdateAsync(int id, Song song, CancellationToken cancellationToken) =>
        await context.Songs
            .Where(s => s.IdSong == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.SongName, song.SongName)
                .SetProperty(s => s.SongPath, song.SongPath)
                .SetProperty(s => s.Plays, song.Plays),
                cancellationToken) > 0;

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        await context.Songs
            .Where(s => s.IdSong == id)
            .ExecuteDeleteAsync(cancellationToken) > 0;
}
