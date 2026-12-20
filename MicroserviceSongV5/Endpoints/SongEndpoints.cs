using MicroserviceSongV5.Data;
using MicroserviceSongV5.Dtos;
using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Endpoints;

public static class SongEndpoints
{
    public static IEndpointRouteBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        var songs = app.MapGroup("/api/songs").WithTags("Songs");

        songs.MapGet("", GetAllAsync)
            .WithName("GetSongs")
            .Produces<List<SongResponse>>();

        songs.MapGet("/{id:int}", GetByIdAsync)
            .WithName("GetSongById")
            .Produces<SongResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        songs.MapPost("", CreateAsync)
            .Produces<SongResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        songs.MapPut("/{id:int}", UpdateAsync)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        songs.MapDelete("/{id:int}", DeleteAsync)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> GetAllAsync(SongDbContext db, CancellationToken ct)
    {
        // No tracking needed for reads; project directly to the response DTO.
        var songs = await db.Songs
            .AsNoTracking()
            .OrderBy(s => s.IdSong)
            .Select(s => new SongResponse(s.IdSong, s.SongName, s.SongPath, s.Plays))
            .ToListAsync(ct);

        return Results.Ok(songs);
    }

    private static async Task<IResult> GetByIdAsync(int id, SongDbContext db, CancellationToken ct)
    {
        var song = await db.Songs
            .AsNoTracking()
            .Where(s => s.IdSong == id)
            .Select(s => new SongResponse(s.IdSong, s.SongName, s.SongPath, s.Plays))
            .FirstOrDefaultAsync(ct);

        return song is null ? SongNotFound(id) : Results.Ok(song);
    }

    private static async Task<IResult> CreateAsync(SongRequest? request, SongDbContext db, CancellationToken ct)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var song = new Song
        {
            SongName = request!.SongName!.Trim(),
            SongPath = request.SongPath!.Trim(),
            // PLAYS is optional on input and defaults to 0 on creation.
            Plays = request.Plays ?? 0
        };

        db.Songs.Add(song);
        await db.SaveChangesAsync(ct);

        var response = ToResponse(song);
        return Results.CreatedAtRoute("GetSongById", new { id = song.IdSong }, response);
    }

    private static async Task<IResult> UpdateAsync(int id, SongRequest? request, SongDbContext db, CancellationToken ct)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var song = await db.Songs.FirstOrDefaultAsync(s => s.IdSong == id, ct);
        if (song is null)
        {
            return SongNotFound(id);
        }

        song.SongName = request!.SongName!.Trim();
        song.SongPath = request.SongPath!.Trim();
        // PUT replaces the resource; a null PLAYS is stored as NULL because the column is nullable.
        song.Plays = request.Plays;

        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }

    private static async Task<IResult> DeleteAsync(int id, SongDbContext db, CancellationToken ct)
    {
        var song = await db.Songs.FirstOrDefaultAsync(s => s.IdSong == id, ct);
        if (song is null)
        {
            return SongNotFound(id);
        }

        db.Songs.Remove(song);
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }

    private static Dictionary<string, string[]> Validate(SongRequest? request)
    {
        var errors = new Dictionary<string, string[]>();

        if (request is null)
        {
            errors["body"] = ["A JSON request body is required."];
            return errors;
        }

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

    // 404s are returned as ProblemDetails, like validation errors.
    private static IResult SongNotFound(int id) =>
        Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Song not found",
            detail: $"No song exists with ID_SONG {id}.");
}
