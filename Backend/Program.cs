using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// 1. Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // your Vite frontend URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var connString = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddSqlite<GameStoreContext>(connString);
var app = builder.Build();

// 2. Use CORS before mapping endpoints
app.UseCors("AllowFrontend");

app.MapGamesEndpoints();
app.MapGenresEndpoint();

await app.MigrateDbAsync();  //properly wait for the task to complete

app.Run();

//CORS (Cross-Origin Resource Sharing) is what allows your React app (running on a different port, e.g. 5173) to make API requests to your .NET backend (5140).