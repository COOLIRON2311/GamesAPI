using System.Linq.Expressions;
using EntityGraphQL.Schema;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers.GraphQL;

public class PublisherMutations(VideoGamesContext context)
{
    readonly VideoGamesContext context = context;

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Publisher>>? CreatePublisher(string publisherName)
    {
        if (context.Publishers.Any(p => p.PublisherName == publisherName))
            return null;

        var publisher = new Publisher
        {
            Id = context.Publishers.Max(p => p.Id) + 1,
            PublisherName = publisherName
        };

        try
        {
            context.Publishers.Add(publisher);
            context.SaveChanges();
            return ctx => publisher;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Publisher>>? UpdatePublisher(int id, string newPublisherName)
    {
        var publisherToUpdate = context.Publishers.Find(id);
        if (publisherToUpdate is null)
            return null;


        if (context.Publishers.Any(p =>
            p.PublisherName == newPublisherName &&
            p.Id != publisherToUpdate.Id)
        )
            return null;

        try
        {
            publisherToUpdate.PublisherName = newPublisherName;
            context.SaveChanges();
            return ctx => publisherToUpdate;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Publisher>>? DeletePublisher(int id)
    {
        var publisher = context.Publishers
            .Include(p => p.GamePublishers)
            .FirstOrDefault(p => p.Id == id);

        if (publisher is null)
            return null;

        if (publisher.GamePublishers.Count != 0)
            return null;

        try
        {
            context.Publishers.Remove(publisher);
            context.SaveChanges();
            return ctx => publisher;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
