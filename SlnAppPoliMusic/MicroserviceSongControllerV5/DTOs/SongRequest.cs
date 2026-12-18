using System.ComponentModel.DataAnnotations;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.DTOs;

// Body of POST and PUT. It has no ID, so clients cannot choose it.
public class SongRequest
{
    [Required]
    [MaxLength(50)]
    public string SongName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string SongPath { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int? Plays { get; set; }

    public Song ToEntity() => new()
    {
        SongName = SongName,
        SongPath = SongPath,
        Plays = Plays
    };
}
