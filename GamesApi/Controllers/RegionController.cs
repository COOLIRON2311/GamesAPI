using System.Net.Mime;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class RegionController : ControllerBase
{
    private readonly VideoGamesContext context;
    private readonly ILogger<RegionController> logger;

    public RegionController(VideoGamesContext context, ILogger<RegionController> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    [HttpPost, Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<IActionResult> Create(Region region)
    {
        if (await context.Regions.AnyAsync(r => r.RegionName == region.RegionName))
            return Conflict();

        try
        {
            region.Id = context.Regions
                .Select(r => r.Id)
                .Max() + 1;
            await context.AddAsync(region);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new {id = region.Id}, region);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpGet, Authorize]
    [ProducesResponseType<List<Region>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Region>>> Read()
    {
        var regions = await context.Regions.ToListAsync();
        return regions;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Region>> Read(int id)
    {
        var region = await context.Regions.FindAsync(id);
        return region is null ? NotFound() : region;
    }

    [HttpPut("{id}"), Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<ActionResult<Region>> Update(int id, Region region)
    {
        var regionToUpdate = await context.Regions.FindAsync(id);
        if (regionToUpdate is null)
            return NotFound();

        if (await context.Regions.AnyAsync(r =>
            r.RegionName == region.RegionName &&
            r.Id != regionToUpdate.Id)
        )
            return Conflict();

        try
        {
            regionToUpdate.RegionName = region.RegionName;
            await context.SaveChangesAsync();
            return Ok(regionToUpdate);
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
        var region = await context.Regions.FindAsync(id);

        if (region is null)
            return NotFound();

        if (await context.RegionSales.AnyAsync(rs => rs.RegionId == region.Id))
            return StatusCode(StatusCodes.Status405MethodNotAllowed);

        try
        {
            context.Regions.Remove(region);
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
