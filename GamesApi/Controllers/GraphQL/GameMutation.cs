using System.Linq.Expressions;
using EntityGraphQL.Schema;
using GamesApi.Data;
using GamesApi.Models;

namespace GamesApi.Controllers.GraphQL;

public class GameMutations(VideoGamesContext context)
{
    readonly VideoGamesContext context = context;

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Game>>? CreateGame(int genreId, string gameName)
    {
        if (context.Genres.Find(genreId) is null)
            return null;

        if (context.Games.Any(g => g.GameName == gameName))
            return null;

        var game = new Game
        {
            Id = context.Games.Max(g => g.Id) + 1,
            GenreId = genreId,
            GameName = gameName
        };

        try
        {
            context.Games.Add(game);
            context.SaveChanges();
            return ctx => game;

        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Game>>? UpdateGame(int id, int newGenreId, string newGameName)
    {
        var gameToUpdate = context.Games.Find(id);
        if (gameToUpdate is null)
            return null;

        if (context.Genres.Find(newGenreId) is null)
            return null;

        if (context.Games.Any(g =>
            g.GameName == newGameName &&
            g.Id != gameToUpdate.Id)
        )
            return null;

        try
        {
            gameToUpdate.GenreId = newGenreId;
            gameToUpdate.GameName = newGameName;
            context.SaveChanges();
            return ctx => gameToUpdate;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [GraphQLMutation]
    public Expression<Func<VideoGamesContext, Game>>? DeleteGame(int id)
    {
        var game = context.Games.Find(id);
        if (game is null)
            return null;

        if (context.GamePublishers.Any(gp => gp.GameId == game.Id))
            return null;

        try
        {
            context.Games.Remove(game);
            context.SaveChanges();
            return ctx => game;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
