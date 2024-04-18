using System.Net.Mime;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GamesApi.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class GamePublisherController : ControllerBase
{
    private readonly VideoGamesContext context;
    private readonly ILogger<GamePublisherController> logger;

    public GamePublisherController(VideoGamesContext context, ILogger<GamePublisherController> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    [HttpPost, Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<IActionResult> Create(GamePublisher gamePublisher)
    {
        if (await context.Games.FindAsync(gamePublisher.GameId) is null)
            return BadRequest(gamePublisher.GameId);

        if (await context.Publishers.FindAsync(gamePublisher.PublisherId) is null)
            return BadRequest(gamePublisher.PublisherId);

        if (await context.GamePublishers.AnyAsync(gp =>
            gp.GameId == gamePublisher.GameId &&
            gp.PublisherId == gamePublisher.PublisherId)
        )
            return Conflict();

        try
        {
            gamePublisher.Id = context.GamePublishers
                .Select(gp => gp.Id)
                .Max() + 1;
            await context.GamePublishers.AddAsync(gamePublisher);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new { id = gamePublisher.Id }, gamePublisher);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpGet, Authorize]
    public async Task<ActionResult<List<GamePublisher>>> Read(long limit = 100)
    {
        var gamePublishers = await context.GamePublishers.Take((int)limit).ToListAsync();
        return gamePublishers;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GamePublisher>> Read(int id)
    {
        var gamePublisher = await context.GamePublishers.FindAsync(id);
        return gamePublisher is null ? NotFound() : gamePublisher;
    }

    [HttpPut("{id}"), Authorize(Roles = "admin")]
    public async Task<ActionResult<GamePublisher>> Update(int id, GamePublisher gamePublisher)
    {
        var gamePublisherToUpdate = await context.GamePublishers.FindAsync(id);
        if (gamePublisherToUpdate is null)
            return NotFound();

        if (await context.Games.FindAsync(gamePublisher.GameId) is null)
            return BadRequest(gamePublisher.GameId);

        if (await context.Publishers.FindAsync(gamePublisher.PublisherId) is null)
            return BadRequest(gamePublisher.PublisherId);

        if (await context.GamePublishers.AnyAsync(gp =>
            gp.GameId == gamePublisher.GameId &&
            gp.PublisherId == gamePublisher.PublisherId &&
            gp.Id != gamePublisherToUpdate.Id)
        )
            return Conflict();

        try
        {
            gamePublisherToUpdate.GameId = gamePublisher.GameId;
            gamePublisherToUpdate.PublisherId = gamePublisher.PublisherId;
            await context.SaveChangesAsync();
            return Ok(gamePublisherToUpdate);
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
        var gamePublisher = await context.GamePublishers.FindAsync(id);

        if (gamePublisher is null)
            return NotFound();

        if (await context.GamePlatforms.AnyAsync(gp => gp.GamePublisherId == gamePublisher.Id))
            return StatusCode(StatusCodes.Status405MethodNotAllowed);

        try
        {
            context.GamePublishers.Remove(gamePublisher);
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
