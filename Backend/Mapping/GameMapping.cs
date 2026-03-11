using System;
using WebApplication1.Dtos;
using WebApplication1.Entities;

namespace WebApplication1.Mapping;

public static class GameMapping
{
    //map a creategamedto instance into a game entity instance
    public static Game ToEntity(this CreateGameDto game)
    //Frontend se jo naya game data aata hai (CreateGameDto), usko Game entity mein badalta hai taake database mein save ho sake.
    {
        return new Game()
        {
            Name = game.Name,
            GenreId = game.GenreId,
            Price = game.Price,
            ReleaseDate = game.ReleaseDate
        };
    }
    public static Game ToEntity(this UpdateGameDto game, int id)
    //UpdateGameDto mein game ka ID nahi hota, sirf wo fields hoti hain jo update karni hain (jaise Name, GenreId, Price, ReleaseDate).Lekin database mein jab kisi game ko update karna ho, to us game ka unique ID (primary key) zaroor chahiye hota hai, taake database ko pata chale ke kaunse game ko update karna hai.Isliye ye method alge se id leta hai, jise backend ya controller se pass kiya jata hai.
    {
        return new Game()
        {
            Id = id,
            Name = game.Name,
            GenreId = game.GenreId,
            Price = game.Price,
            ReleaseDate = game.ReleaseDate
        };
    }

    //help us map a game entity back in game DTO
    public static GameSummaryDto ToGameSummaryDto(this Game game)
    {
        return new(
               game.Id,
               game.Name,
               game.Genre!.Name,
               game.Price,
               game.ReleaseDate
           );
    }
    
    public static GameDetailsDto ToGameDetailsDto(this Game game)
    {
         return new(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );
    }
}
