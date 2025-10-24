using FutebolApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=futebol.db"));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/times", async (AppDbContext db) =>
    await db.Times.ToListAsync());

app.MapGet("/times/{id}", async (int id, AppDbContext db) =>
{
    var time = await db.Times.FindAsync(id);
    return time is not null ? Results.Ok(time) : Results.NotFound("Time not found");
});

app.MapPost("/times", async (AppDbContext db, Time time) =>
{
    db.Times.Add(time);
    await db.SaveChangesAsync();
    return Results.Created($"/times/{time.Id}", time);
});

app.Run();
