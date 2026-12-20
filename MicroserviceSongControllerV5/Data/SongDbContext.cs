using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

public class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // The table already exists, so the entity is mapped explicitly to its table and column names.
        modelBuilder.Entity<Song>(entity =>
        {
            entity.ToTable("TBL_SONG");
            entity.HasKey(s => s.IdSong);

            entity.Property(s => s.IdSong)
                .HasColumnName("ID_SONG")
                .ValueGeneratedOnAdd();

            entity.Property(s => s.SongName)
                .HasColumnName("SONG_NAME")
                .HasMaxLength(50)
                .IsUnicode(false) // varchar, not nvarchar
                .IsRequired();

            entity.Property(s => s.SongPath)
                .HasColumnName("SONG_PATH")
                .HasMaxLength(255)
                .IsUnicode(false) // varchar, not nvarchar
                .IsRequired();

            entity.Property(s => s.Plays)
                .HasColumnName("PLAYS"); // int? maps to a nullable int column
        });
    }
}
