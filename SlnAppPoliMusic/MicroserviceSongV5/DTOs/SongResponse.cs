using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.DTOs;

// Shape returned to clients, so the entity is not exposed.
public record SongResponse(int IdSong, string SongName, string SongPath, int? Plays)
{
    public static SongResponse FromEntity(Song song) =>
        new(song.IdSong, song.SongName, song.SongPath, song.Plays);
}
