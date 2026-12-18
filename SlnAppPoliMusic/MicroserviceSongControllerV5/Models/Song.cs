using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Models;

// Entity mapped to the existing TBL_SONG table (database-first: the schema is never altered).
[Table("TBL_SONG")]
public class Song
{
    // IDENTITY column: SQL Server generates the value.
    [Key]
    [Column("ID_SONG")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdSong { get; set; }

    // [Unicode(false)] maps the string to varchar instead of nvarchar.
    [Column("SONG_NAME")]
    [MaxLength(50)]
    [Unicode(false)]
    public string SongName { get; set; } = string.Empty;

    [Column("SONG_PATH")]
    [MaxLength(255)]
    [Unicode(false)]
    public string SongPath { get; set; } = string.Empty;

    // Nullable column.
    [Column("PLAYS")]
    public int? Plays { get; set; }
}
