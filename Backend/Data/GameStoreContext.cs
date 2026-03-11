//ye file app aur database ke beech bridge ka kaam karti hai.Matlab, ye class tumhare app ko database se connect karne aur uske saath baat karne me madad karti hai.

using System;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Entities;

namespace WebApplication1.Data;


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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Genre>().HasData(
        new Genre { Id = 1, Name = "Fighting" },
        new Genre { Id = 2, Name = "Roleplaying" },
        new Genre { Id = 3, Name = "Sports" },
        new Genre { Id = 4, Name = "Racing" },
        new Genre { Id = 5, Name = "Kids and Family" }
    );
}

    
}
