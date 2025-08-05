using System;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Entities;

namespace WebApplication1.Data;

//This file defines your database context for Entity Framework Core (EF Core), and it’s essential for communicating with your database.

//🧱 3 things you need:
//Entities (like Game, Genre) → act like tables
//DbContext (like GameStoreContext) → the bridge between your app and the database
//Configuration (connection string, Program.cs setup) → to connect to your DB

//DbContextOptions<GameStoreContext> = This is a class that stores all the settings EF Core needs to connect and work with the database.

//DbSet helps EF Core handle the conversion between C# and SQL automatically.


public class GameStoreContext(DbContextOptions<GameStoreContext> options)
    : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Genre> Genres => Set<Genre>();
}
