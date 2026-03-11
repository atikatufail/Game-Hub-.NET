//Ye file check karti hai ke kya tumhari app ke C# code me (jaise nayi game ya naya column add karna) koi naya database ka structure (table ya column) badla hai, aur agar badla hai to automatically woh changes database me apply kar deti hai, taake tumhe manually SQL commands nahi likhni padhen; Entity Framework yeh kaam karta hai ke C# ki classes aur database ke beech connection banaye aur data ko sahi tarah database me store kare.

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Data;

public static class DataExtensions
{
//Without async/Task, your app would freeze or wait until migration completes, which could take time.
//Using Task makes your app more responsive and able to do other work while waiting.


    public static async Task MigrateDbAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();  // jahan se hum apni zarurat ki cheezein le sakte hain.
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>(); //ismay se hum apna "GameStoreContext" nikal rahe hain, jo humare database ko samajhta hai aur uske saath baat karta hai.
        await dbContext.Database.MigrateAsync(); // database ko update karo taake wo app ke naye design ke mutabiq ho jaye.
    }
}
