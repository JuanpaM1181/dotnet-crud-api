using Microsoft.EntityFrameworkCore;
using DotnetCrudApi.Data;
using DotnetCrudApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GameDb>(opt => opt.UseInMemoryDatabase("GameList"));
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// GET /games
app.MapGet("/games", async (GameDb db) =>
    await db.Games.ToListAsync());

// GET /games/{id}
app.MapGet("/games/{id}", async (int id, GameDb db) =>
    await db.Games.FindAsync(id) is Game game
        ? Results.Ok(game)
        : Results.NotFound());

// POST /games
app.MapPost("/games", async (Game game, GameDb db) =>
{
    db.Games.Add(game);
    await db.SaveChangesAsync();
    return Results.Created($"/games/{game.Id}", game);
});

// PUT /games/{id}
app.MapPut("/games/{id}", async (int id, Game input, GameDb db) =>
{
    var game = await db.Games.FindAsync(id);
    if (game is null) return Results.NotFound();

    game.Title = input.Title;
    game.Genre = input.Genre;
    game.Platform = input.Platform;
    game.ReleaseYear = input.ReleaseYear;
    game.IsCompleted = input.IsCompleted;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// DELETE /games/{id}
app.MapDelete("/games/{id}", async (int id, GameDb db) =>
{
    var game = await db.Games.FindAsync(id);
    if (game is null) return Results.NotFound();

    db.Games.Remove(game);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
