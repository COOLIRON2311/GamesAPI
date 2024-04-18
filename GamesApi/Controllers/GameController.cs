using System.Net.Mime;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class GameController : ControllerBase
{
    private readonly VideoGamesContext context;
    private readonly ILogger<GameController> logger;
    public GameController(VideoGamesContext context, ILogger<GameController> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    [HttpPost, Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<IActionResult> Create(Game game)
    {
        if (await context.Genres.FindAsync(game.GenreId) is null)
            return BadRequest(game.GenreId);

        if (await context.Games.AnyAsync(g => g.GameName == game.GameName))
            return Conflict();

        try
        {
            game.Id = context.Games.Select(g => g.Id).Max() + 1;
            await context.Games.AddAsync(game);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new {id = game.Id}, game);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpGet, Authorize]
    public async Task<ActionResult<List<Game>>> Read(long limit=100)
    {
        var games = await context.Games.Take((int)limit).ToListAsync();
        return games;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Game>> Read(int id)
    {
        var game = await context.Games.FindAsync(id);
        return game is null ? NotFound() : game;
    }

    [HttpPut("{id}"), Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<ActionResult<Game>> Update(int id, Game game)
    {
        var gameToUpdate = await context.Games.FindAsync(id);
        if (gameToUpdate is null)
            return NotFound();

        if (await context.Genres.FindAsync(game.GenreId) is null)
            return BadRequest(game.GenreId);

        if (await context.Games.AnyAsync(g =>
            g.GameName == game.GameName &&
            g.Id != gameToUpdate.Id)
        )
            return Conflict();

        try
        {
            gameToUpdate.GenreId = game.GenreId;
            gameToUpdate.GameName = game.GameName;
            await context.SaveChangesAsync();
            return Ok(gameToUpdate);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpDelete("{id}"), Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var game = await context.Games.FindAsync(id);

        if (game is null)
            return NotFound();

        if (await context.GamePublishers.AnyAsync(gp => gp.GameId == game.Id))
            return StatusCode(StatusCodes.Status405MethodNotAllowed);

        try
        {
            context.Games.Remove(game);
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
