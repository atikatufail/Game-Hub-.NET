using System;
using WebApplication1.Dtos;

namespace WebApplication1.Endpoints;

    public static class GammeEndpoints
    {
        private static readonly List<GameDto> games = [
            new (
            1,
            "Street Fighter",
            "Fighting",
            19.33M,
            new DateOnly(1992, 7, 15)
        ),new (
            2,
            "Final Fantacy",
            "Fantacy",
            1.33M,
            new DateOnly(1998, 3, 15)
        ),new (
            3,
            "FIFA 23",
            "Sports",
            19.33M,
            new DateOnly(2015, 6, 23)
        ),
    ];

    

    public static RouteGroupBuilder  MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("games")
                        .WithParameterValidation();

        const string GetGameEndpointName = "GetGame";

        //GET GAMES
        group.MapGet("/", () => games);

        //GET games/1 (Specific game)
        group.MapGet("/{id}", (int id) =>
        {
            GameDto? game = games.Find(game => game.Id == id);

            return game is null ? Results.NotFound() : Results.Ok(game);

        }).WithName(GetGameEndpointName);

        //POST /game
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            GameDto game = new(
                games.Count + 1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate);

            games.Add(game);

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);

        });  //.WithParameterValidation();

        
        //PUT /games
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }
            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );


            return Results.NoContent();
        });

        //DELETE /game/1
        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(game => game.Id == id);

            return Results.NoContent();
        });

        return group;

    }
}
