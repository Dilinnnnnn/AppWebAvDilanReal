namespace MicroserviceSongControllerV5.Models;

// Mirrors the existing TBL_SONG table; column mapping is configured in SongDbContext.
public class Song
{
    public int IdSong { get; set; }
    public string SongName { get; set; } = string.Empty;
    public string SongPath { get; set; } = string.Empty;
    public int? Plays { get; set; }
}
