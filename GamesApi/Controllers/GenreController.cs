using System.Net.Mime;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class GenreController : ControllerBase
{
    private readonly VideoGamesContext context;
    private readonly ILogger<GenreController> logger;

    public GenreController(VideoGamesContext context, ILogger<GenreController> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    [HttpPost, Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    // [ProducesResponseType(StatusCodes.Status201Created)]
    // [ProducesResponseType(StatusCodes.Status409Conflict)]
    // [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(Genre genre)
    {
        if (await context.Genres.AnyAsync(g => g.GenreName == genre.GenreName))
            return Conflict();

        try
        {
            genre.Id = context.Genres
                .Select(g => g.Id)
                .Max() + 1;
            await context.Genres.AddAsync(genre);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new { id = genre.Id }, genre);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpGet, Authorize]
    // [ProducesResponseType<List<Genre>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Genre>>> Read()
    {
        var genres = await context.Genres.ToListAsync();
        return genres;
    }

    [HttpGet("{id}")]
    // [ProducesResponseType<Genre>(StatusCodes.Status200OK)]
    // [ProducesResponseType(StatusCodes.Status400BadRequest)]
    // [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Genre>> Read(int id)
    {
        var genre = await context.Genres.FindAsync(id);
        return genre is null ? NotFound() : genre;
    }

    [HttpPut("{id}"), Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    // [ProducesResponseType<Genre>(StatusCodes.Status200OK)]
    // [ProducesResponseType(StatusCodes.Status404NotFound)]
    // [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Genre>> Update(int id, Genre genre)
    {
        var genreToUpdate = await context.Genres.FindAsync(id);
        if (genreToUpdate is null)
            return NotFound();

        if (await context.Genres.AnyAsync(g =>
            g.GenreName == genre.GenreName &&
            g.Id != genreToUpdate.Id)
        )
            return Conflict();

        try
        {
            genreToUpdate.GenreName = genre.GenreName;
            await context.SaveChangesAsync();
            return Ok(genreToUpdate);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpDelete("{id}"), Authorize(Roles = "admin")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // [ProducesResponseType(StatusCodes.Status404NotFound)]
    // [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    // [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id)
    {
        var genre = await context.Genres
            .Include(g => g.Games)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (genre is null)
            return NotFound();

        if (genre.Games.Count != 0)
            return StatusCode(StatusCodes.Status405MethodNotAllowed);

        try
        {
            context.Genres.Remove(genre);
            await context.SaveChangesAsync();
            return Ok();
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }
}
