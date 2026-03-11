using System;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Mapping;

namespace WebApplication1.Endpoints;

public static class GenresEndpoints
{
    public static RouteGroupBuilder MapGenresEndpoint(this WebApplication app)
    {
        var group = app.MapGroup("genres");

        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Genres
                            .Select(genre => genre.ToDto()) //database data ko DTO me convert karna (sirf client ko dikhane wala data).
                            .AsNoTracking()
                            .ToListAsync()
        );

        return group;
    }
}
