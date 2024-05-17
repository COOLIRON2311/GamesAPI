using System.Linq.Expressions;
using EntityGraphQL.Schema;
using GamesApi.Data;
using GamesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers.GraphQL;

public class GenreMutations(VideoGamesContext context)
{
    readonly VideoGamesContext context = context;

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Genre>>? CreateGenre(string genreName)
    {
        if (context.Genres.Any(g => g.GenreName == genreName))
            return null;

        var genre = new Genre
        {
            Id = context.Genres.Max(g => g.Id) + 1,
            GenreName = genreName
        };

        try
        {
            context.Genres.Add(genre);
            context.SaveChanges();
            return ctx => genre;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Genre>>? UpdateGenre(int id, string newGenreName)
    {
        var genreToUpdate = context.Genres.Find(id);
        if (genreToUpdate is null)
            return null;

        if (context.Genres.Any(g =>
            g.GenreName == newGenreName &&
            g.Id != genreToUpdate.Id)
        )
            return null;

        try
        {
            genreToUpdate.GenreName = newGenreName;
            context.SaveChanges();
            return ctx => genreToUpdate;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Genre>>? DeleteGenre(int id)
    {
        var genre = context.Genres
            .Include(g => g.Games)
            .FirstOrDefault(g => g.Id == id);

        if (genre is null)
            return null;

        if (genre.Games.Count != 0)
            return null;

        try
        {
            context.Genres.Remove(genre);
            context.SaveChanges();
            return ctx => genre;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
