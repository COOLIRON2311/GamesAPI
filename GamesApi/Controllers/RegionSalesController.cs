using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class RegionSalesController : ControllerBase
{
    private readonly VideoGamesContext context;
    private readonly ILogger<RegionSalesController> logger;

    public RegionSalesController(VideoGamesContext context, ILogger<RegionSalesController> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    [HttpPost, Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(RegionSale regionSale)
    {
        if (await context.Regions.FindAsync(regionSale.RegionId) is null)
            return BadRequest(regionSale.RegionId);

        if (await context.GamePlatforms.FindAsync(regionSale.GamePlatformId) is null)
            return BadRequest(regionSale.GamePlatformId);

        if (await context.RegionSales.AnyAsync(rs =>
            rs.RegionId == regionSale.RegionId &&
            rs.GamePlatformId == regionSale.GamePlatformId)
        )
            return Conflict();

        try
        {
            await context.RegionSales.AddAsync(regionSale);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), regionSale);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    /// <summary>
    /// Achtung! Swagger shits its pants while processing this request
    /// if <c>limit</c> is not set to some low value like 100
    /// </summary>
    [HttpGet, Authorize]
    public async Task<ActionResult<List<RegionSale>>> Read(long limit = 100)
    {
        var regionSales = await context.RegionSales.Take((int)limit).ToListAsync();
        return regionSales;
    }

    [HttpGet("{regionId}/{gamePlatformId}")]
    public async Task<ActionResult<RegionSale>> Read(int regionId, int gamePlatformId)
    {
        var regionSale = await context.RegionSales.FindAsync(regionId, gamePlatformId);
        return regionSale is null ? NotFound() : regionSale;
    }

    [HttpPut("{regionId}/{gamePlatformId}"), Authorize(Roles = "admin")]
    public async Task<ActionResult<RegionSale>> Update(int regionId, int gamePlatformId, RegionSale regionSale)
    {
        var regionSaleToUpdate = await context.RegionSales.FindAsync(regionId, gamePlatformId);

        if (regionSaleToUpdate is null)
            return NotFound();

        try
        {
            regionSaleToUpdate.NumSales = regionSale.NumSales;
            await context.SaveChangesAsync();
            return Ok(regionSaleToUpdate);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }

    [HttpDelete("{regionId}/{gamePlatformId}"), Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int regionId, int gamePlatformId)
    {
        var regionSale = await context.RegionSales.FindAsync(regionId, gamePlatformId);

        if (regionSale is null)
            return NotFound();

        try
        {
            context.RegionSales.Remove(regionSale);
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
