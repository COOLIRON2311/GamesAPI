using System.Net.Mime;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class GamePlatformController : ControllerBase
{
    private readonly VideoGamesContext context;
    private readonly ILogger<GamePlatformController> logger;

    public GamePlatformController(VideoGamesContext context, ILogger<GamePlatformController> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    [HttpPost, Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<IActionResult> Create(GamePlatform gamePlatform)
    {
        if (await context.GamePublishers.FindAsync(gamePlatform.GamePublisherId) is null)
            return BadRequest(gamePlatform.GamePublisherId);

        if (await context.Platforms.FindAsync(gamePlatform.PlatformId) is null)
            return BadRequest(gamePlatform.PlatformId);

        if (await context.GamePlatforms.AnyAsync(gp =>
            gp.GamePublisherId == gamePlatform.GamePublisherId &&
            gp.PlatformId == gamePlatform.PlatformId &&
            gp.ReleaseYear == gamePlatform.ReleaseYear)
        )
            return Conflict();

        try
        {
            gamePlatform.Id = context.GamePlatforms
                .Select(gp => gp.Id)
                .Max() + 1;
            await context.GamePlatforms.AddAsync(gamePlatform);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new { id = gamePlatform.Id }, gamePlatform);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpGet, Authorize]
    public async Task<ActionResult<List<GamePlatform>>> Read(long limit=100)
    {
        var gamePlatforms = await context.GamePlatforms.Take((int)limit).ToListAsync();
        return gamePlatforms;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GamePlatform>> Read(int id)
    {
        var gamePlatform = await context.GamePlatforms.FindAsync(id);
        return gamePlatform is null ? NotFound() : gamePlatform;
    }

    [HttpPut("{id}"), Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<ActionResult<GamePlatform>> Update(int id, GamePlatform gamePlatform)
    {
        var gamePlatformToUpdate = await context.GamePlatforms.FindAsync(id);
        if (gamePlatformToUpdate is null)
            return NotFound();

        if (await context.GamePublishers.FindAsync(gamePlatform.GamePublisherId) is null)
            return BadRequest(gamePlatform.GamePublisherId);

        if (await context.Platforms.FindAsync(gamePlatform.PlatformId) is null)
            return BadRequest(gamePlatform.PlatformId);

        if (await context.GamePlatforms.AnyAsync(gp =>
            gp.GamePublisherId == gamePlatform.GamePublisherId &&
            gp.PlatformId == gamePlatform.PlatformId &&
            gp.ReleaseYear == gamePlatform.ReleaseYear &&
            gp.Id != gamePlatformToUpdate.Id)
        )
            return Conflict();

        try
        {
            gamePlatformToUpdate.GamePublisherId = gamePlatform.GamePublisherId;
            gamePlatformToUpdate.PlatformId = gamePlatform.PlatformId;
            gamePlatformToUpdate.ReleaseYear = gamePlatform.ReleaseYear;
            await context.SaveChangesAsync();
            return Ok(gamePlatformToUpdate);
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
        var gamePlatform = await context.GamePlatforms.FindAsync(id);

        if (gamePlatform is null)
            return NotFound();

        if (await context.RegionSales.AnyAsync(rs => rs.GamePlatformId == gamePlatform.Id))
            return StatusCode(StatusCodes.Status405MethodNotAllowed);

        try
        {
            context.GamePlatforms.Remove(gamePlatform);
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
