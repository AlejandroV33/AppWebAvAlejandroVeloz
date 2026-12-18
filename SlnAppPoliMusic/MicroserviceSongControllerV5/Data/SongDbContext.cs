using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

// Unit of work over the database. The provider and connection string are supplied by DI in Program.cs.
public class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    // Table and column mapping is declared on the Song entity.
    public DbSet<Song> Songs => Set<Song>();
}
