using MicroserviceSongControllerV5.Dtos;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

[ApiController]
[Route("api/songs")]
public class SongsController : ControllerBase
{
    private readonly ISongRepository _songRepository;

    // Constructor injection: DI resolves ISongRepository -> SongRepository (scoped per request).
    public SongsController(ISongRepository songRepository)
    {
        _songRepository = songRepository;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SongResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SongResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var songs = await _songRepository.GetAllAsync(cancellationToken);
        return Ok(songs.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SongResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SongResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var song = await _songRepository.GetByIdAsync(id, cancellationToken);
        return song is null ? SongNotFound(id) : Ok(ToResponse(song));
    }

    [HttpPost]
    [ProducesResponseType(typeof(SongResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SongResponse>> Create(SongRequest request, CancellationToken cancellationToken)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
        {
            return ValidationErrors(errors);
        }

        var song = new Song
        {
            SongName = request.SongName!.Trim(),
            SongPath = request.SongPath!.Trim(),
            // PLAYS is optional on input and defaults to 0 on creation.
            Plays = request.Plays ?? 0
        };

        await _songRepository.CreateAsync(song, cancellationToken);

        var response = ToResponse(song);
        // 201 Created with Location header pointing to GET /api/songs/{id}.
        return CreatedAtAction(nameof(GetById), new { id = song.IdSong }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, SongRequest request, CancellationToken cancellationToken)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
        {
            return ValidationErrors(errors);
        }

        var song = new Song
        {
            SongName = request.SongName!.Trim(),
            SongPath = request.SongPath!.Trim(),
            // PUT replaces the resource; a null PLAYS is stored as NULL because the column is nullable.
            Plays = request.Plays
        };

        var updated = await _songRepository.UpdateAsync(id, song, cancellationToken);
        return updated ? NoContent() : SongNotFound(id);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _songRepository.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : SongNotFound(id);
    }

    private static Dictionary<string, string[]> Validate(SongRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        var songName = request.SongName?.Trim();
        if (string.IsNullOrEmpty(songName))
        {
            errors["songName"] = ["SONG_NAME is required."];
        }
        else if (songName.Length > 50)
        {
            errors["songName"] = ["SONG_NAME cannot exceed 50 characters."];
        }

        var songPath = request.SongPath?.Trim();
        if (string.IsNullOrEmpty(songPath))
        {
            errors["songPath"] = ["SONG_PATH is required."];
        }
        else if (songPath.Length > 255)
        {
            errors["songPath"] = ["SONG_PATH cannot exceed 255 characters."];
        }

        if (request.Plays < 0)
        {
            errors["plays"] = ["PLAYS cannot be negative."];
        }

        return errors;
    }

    private static SongResponse ToResponse(Song song) =>
        new(song.IdSong, song.SongName, song.SongPath, song.Plays);

    // Copies manual validation errors into ModelState so [ApiController] returns ValidationProblemDetails (400).
    private ActionResult ValidationErrors(Dictionary<string, string[]> errors)
    {
        foreach (var (field, messages) in errors)
        {
            foreach (var message in messages)
            {
                ModelState.AddModelError(field, message);
            }
        }

        return ValidationProblem(ModelState);
    }

    // 404s are returned as ProblemDetails, like validation errors.
    private ObjectResult SongNotFound(int id) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Song not found",
            detail: $"No song exists with ID_SONG {id}.");
}
