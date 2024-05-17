using System.Linq.Expressions;
using EntityGraphQL.Schema;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers.GraphQL;

public class PlatformMutations(VideoGamesContext context)
{
    readonly VideoGamesContext context = context;

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Platform>>? CreatePlatform(string platformName)
    {
        if (context.Platforms.Any(p => p.PlatformName == platformName))
            return null;

        var platform = new Platform
        {
            Id = context.Platforms.Max(p => p.Id) + 1,
            PlatformName = platformName
        };

        try
        {
            context.Platforms.Add(platform);
            context.SaveChanges();
            return ctx => platform;
        }
        catch (Exception)
        {
            return null;
            throw;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Platform>>? UpdatePlatform(int id, string newPlatformName)
    {
        var platformToUpdate = context.Platforms.Find(id);
        if (platformToUpdate is null)
            return null;

        if (context.Platforms.Any(p =>
            p.PlatformName == newPlatformName &&
            p.Id != platformToUpdate.Id)
        )
            return null;

        try
        {
            platformToUpdate.PlatformName = newPlatformName;
            context.SaveChanges();
            return ctx => platformToUpdate;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Platform>>? DeletePlatform(int id)
    {
        var platform = context.Platforms
            .Include(p => p.GamePlatforms)
            .FirstOrDefault(p => p.Id == id);

        if (platform is null)
            return null;

        if (platform.GamePlatforms.Count != 0)
            return null;

        try
        {
            context.Platforms.Remove(platform);
            context.SaveChanges();
            return ctx => platform;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
