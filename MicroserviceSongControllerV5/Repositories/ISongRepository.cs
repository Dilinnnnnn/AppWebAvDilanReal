using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

// Data-access contract injected into SongsController through its constructor.
public interface ISongRepository
{
    Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken);

    Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Song> CreateAsync(Song song, CancellationToken cancellationToken);

    // Returns false when no song exists with the given ID_SONG.
    Task<bool> UpdateAsync(int id, Song song, CancellationToken cancellationToken);

    // Returns false when no song exists with the given ID_SONG.
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
