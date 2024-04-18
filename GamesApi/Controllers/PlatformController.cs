using System.Net.Mime;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class PlatformController : ControllerBase
{
    private readonly VideoGamesContext context;
    private readonly ILogger<PlatformController> logger;
    public PlatformController(VideoGamesContext context, ILogger<PlatformController> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    [HttpPost, Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<IActionResult> Create(Platform platform)
    {
        if (await context.Platforms.AnyAsync(p => p.PlatformName == platform.PlatformName))
            return Conflict();

        try
        {
            platform.Id = context.Platforms
                .Select(p => p.Id)
                .Max() + 1;
            await context.Platforms.AddAsync(platform);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new {id = platform.Id}, platform);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpGet, Authorize]
    public async Task<ActionResult<List<Platform>>> Read()
    {
        var platforms = await context.Platforms.ToListAsync();
        return platforms;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Platform>> Read(int id)
    {
        var platform = await context.Platforms.FindAsync(id);
        return platform is null ? NotFound() : platform;
    }

    [HttpPut("{id}"), Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<ActionResult<Platform>> Update(int id, Platform platform)
    {
        var platformToUpdate = await context.Platforms.FindAsync(id);
        if (platformToUpdate is null)
            return NotFound();

        if (await context.Platforms.AnyAsync(p =>
            p.PlatformName == platform.PlatformName &&
            p.Id != platformToUpdate.Id)
        )
            return Conflict();

        try
        {
            platformToUpdate.PlatformName = platform.PlatformName;
            await context.SaveChangesAsync();
            return Ok(platformToUpdate);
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
        var platform = await context.Platforms
            .Include(p => p.GamePlatforms)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (platform is null)
            return NotFound();

        if (platform.GamePlatforms.Count != 0)
            return StatusCode(StatusCodes.Status405MethodNotAllowed);

        try
        {
            context.Platforms.Remove(platform);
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
