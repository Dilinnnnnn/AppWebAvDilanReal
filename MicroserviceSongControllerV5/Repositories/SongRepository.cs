using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Repositories;

// EF Core implementation of ISongRepository, registered with AddScoped in Program.cs.
public class SongRepository : ISongRepository
{
    private readonly SongDbContext _db;

    public SongRepository(SongDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken) =>
        await _db.Songs
            .AsNoTracking()
            .OrderBy(s => s.IdSong)
            .ToListAsync(cancellationToken);

    public async Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        await _db.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.IdSong == id, cancellationToken);

    public async Task<Song> CreateAsync(Song song, CancellationToken cancellationToken)
    {
        _db.Songs.Add(song);
        await _db.SaveChangesAsync(cancellationToken);

        // EF Core fills ID_SONG after the INSERT, so the controller can build the Location header.
        return song;
    }

    public async Task<bool> UpdateAsync(int id, Song song, CancellationToken cancellationToken)
    {
        // The entity is tracked here so only the three editable columns are sent in the UPDATE.
        var existing = await _db.Songs.FirstOrDefaultAsync(s => s.IdSong == id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        existing.SongName = song.SongName;
        existing.SongPath = song.SongPath;
        existing.Plays = song.Plays;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var existing = await _db.Songs.FirstOrDefaultAsync(s => s.IdSong == id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        _db.Songs.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
