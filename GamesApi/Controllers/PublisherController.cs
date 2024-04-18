using System.Net.Mime;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class PublisherController : ControllerBase
{
    private readonly VideoGamesContext context;
    private readonly ILogger<PublisherController> logger;

    public PublisherController(VideoGamesContext context, ILogger<PublisherController> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    [HttpPost, Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<IActionResult> Create(Publisher publisher)
    {
        if (await context.Publishers.AnyAsync(p => p.PublisherName == publisher.PublisherName))
            return Conflict();

        try
        {
            publisher.Id = context.Publishers
                .Select(p => p.Id)
                .Max() + 1;
            await context.Publishers.AddAsync(publisher);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new { id = publisher.Id }, publisher);
        }
        catch (Exception e)
        {
            // logger.LogError(e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }


    [HttpGet, Authorize]
    public async Task<ActionResult<List<Publisher>>> Read()
    {
        var publishers = await context.Publishers.ToListAsync();
        return publishers;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Publisher>> Read(int id)
    {
        var publisher = await context.Publishers.FindAsync(id);
        return publisher is null ? NotFound() : publisher;
    }

    [HttpPut("{id}"), Authorize(Roles = "admin")]
    [Consumes(MediaTypeNames.Application.Json)]
    public async Task<ActionResult<Publisher>> Update(int id, Publisher publisher)
    {
        var publisherToUpdate = await context.Publishers.FindAsync(id);
        if (publisherToUpdate is null)
            return NotFound();

        if (await context.Publishers.AnyAsync(p =>
            p.PublisherName == publisher.PublisherName &&
            p.Id != publisherToUpdate.Id)
        )
            return Conflict();

        try
        {
            publisherToUpdate.PublisherName = publisher.PublisherName;
            await context.SaveChangesAsync();
            return Ok(publisherToUpdate);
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
        var publisher = await context.Publishers
            .Include(p => p.GamePublishers)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (publisher is null)
            return NotFound();

        if (publisher.GamePublishers.Count != 0)
            return StatusCode(StatusCodes.Status405MethodNotAllowed);

        try
        {
            context.Publishers.Remove(publisher);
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
