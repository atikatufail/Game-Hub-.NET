using System;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Entities;
using WebApplication1.Mapping;

namespace WebApplication1.Endpoints;

    public static class GameEndpoints
    {
    const string GetGameEndpointName = "GetGame";

//RouteGroupBuilder /games se related saare endpoints (GET, POST, PUT, DELETE) ek group me rakhta hai.


    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("games")
                       .WithParameterValidation();



        //GET GAMES
        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Games
                     .Include(game => game.Genre) //if we dont do this genre property is going to empty
                     .Select(game => game.ToGameSummaryDto()) //atabase data ko DTO me convert karo (sirf client ko dikhana wala data).
                     .AsNoTracking()  //i dont need to do any tracking of the returned entity just send them back to client 
                     .ToListAsync()); //data ko list me fetch karo asynchronously.

        //GET games/1 (Specific game)
        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            //change this line so that it uses they context and the game entity instead
            //GameDto? game = games.Find(game => game.Id == id);

            Game? game = await dbContext.Games.FindAsync(id);  //try to find game within the current set of games that are in meory rn

            return game is null ?
                Results.NotFound() : Results.Ok(game.ToGameDetailsDto());
        })
        .WithName(GetGameEndpointName);



        //POST /game
        group.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            // GameDto game = new(
            //     games.Count + 1,
            //     newGame.Name,
            //     newGame.Genre,
            //     newGame.Price,
            //     newGame.ReleaseDate);

            Game game = newGame.ToEntity();
            //in gamedetailsdto we dont have Genre as an actual obj but just and genreID, becoz of that we no longer need to assign genre over here. becoz EF will take care of properly assign the genre into game table

            //game.Genre = dbContext.Genres.Find(newGame.GenreId);


            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();



            //games.Add(game);

            return Results.CreatedAtRoute(
                GetGameEndpointName,
                new { id = game.Id },
                game.ToGameDetailsDto());

        });  //.WithParameterValidation();




        //PUT /games
        group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
        {
            // looks in old game list, to find existing below is the code
            // var index = games.FindIndex(game => game.Id == id);

            var existingGame = await dbContext.Games.FindAsync(id);

            if (existingGame is null)
            {
                return Results.NotFound();
            }
            // games[index] = new GameSummaryDto(
            //     id,
            //     updatedGame.Name,
            //     updatedGame.Genre,
            //     updatedGame.Price,
            //     updatedGame.ReleaseDate
            // );

            //to locate the existing entry inside our DB context and replace it brand new entity that we are crating above

            dbContext.Entry(existingGame) //Ye row track kar lo.
                        .CurrentValues  //iske andar ke current data ko access karo
                        .SetValues(updatedGame.ToEntity(id));

            await dbContext.SaveChangesAsync();


            return Results.NoContent();
        });



        //DELETE /game/1
        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            //games.RemoveAll(game => game.Id == id);

            // this below is efficient bcoz we dont have to find entity just to say hey entity framework keep track of the entity i am going to delete
            await dbContext.Games
                .Where(game => game.Id == id)
                .ExecuteDeleteAsync();

            return Results.NoContent();
        });

        return group;

    }
}
