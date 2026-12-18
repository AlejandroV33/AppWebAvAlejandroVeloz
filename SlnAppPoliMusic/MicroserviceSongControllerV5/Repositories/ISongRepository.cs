using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

public interface ISongRepository
{
    Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken);

    Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Song> AddAsync(Song song, CancellationToken cancellationToken);

    // Returns false when no song has the given id.
    Task<bool> UpdateAsync(int id, Song song, CancellationToken cancellationToken);

    // Returns false when no song has the given id.
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
