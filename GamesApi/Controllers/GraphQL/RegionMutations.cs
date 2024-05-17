using System.Linq.Expressions;
using EntityGraphQL.Schema;
using GamesApi.Data;
using GamesApi.Models;

namespace GamesApi.Controllers.GraphQL;

public class RegionMutations(VideoGamesContext context)
{
    readonly VideoGamesContext context = context;

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Region>>? CreateRegion(string regionName)
    {
        if (context.Regions.Any(r => r.RegionName == regionName))
            return null;

        var region = new Region {
            Id = context.Regions.Max(r => r.Id) + 1,
            RegionName = regionName
        };

        try
        {
            context.Regions.Add(region);
            context.SaveChanges();
            return ctx => region;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Region>>? UpdateRegion(int id, string newRegionName)
    {
        var regionToUpdate = context.Regions.Find(id);
        if (regionToUpdate is null)
            return null;

        if (context.Regions.Any(r =>
            r.RegionName == newRegionName &&
            r.Id != regionToUpdate.Id)
        )
            return null;

        try
        {
            regionToUpdate.RegionName = newRegionName;
            context.SaveChanges();
            return ctx => regionToUpdate;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Region>>? DeleteRegion(int id)
    {
        var region = context.Regions.Find(id);

        if (region is null)
            return null;

        if (context.RegionSales.Any(rs => rs.RegionId == region.Id))
            return null;

        try
        {
            context.Regions.Remove(region);
            context.SaveChanges();
            return ctx => region;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
