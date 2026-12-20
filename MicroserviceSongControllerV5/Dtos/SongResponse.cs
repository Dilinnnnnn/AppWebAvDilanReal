namespace MicroserviceSongControllerV5.Dtos;

// Response DTO: only this shape is returned to clients, never the EF entity.
public record SongResponse(int IdSong, string SongName, string SongPath, int? Plays);
