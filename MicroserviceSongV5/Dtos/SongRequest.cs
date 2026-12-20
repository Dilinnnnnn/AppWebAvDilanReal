namespace MicroserviceSongV5.Dtos;

// Request DTO for POST and PUT. It intentionally has no ID_SONG, so clients cannot set the identity value.
// Members are nullable so the endpoint can return validation ProblemDetails for missing fields.
public record SongRequest(string? SongName, string? SongPath, int? Plays);
