using Game.Api.Dtos;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDto> games = [
    new  ( 1,  "Game 1", "Action", "Publisher 1",  DateTime.Now,  59.99m ),
    new  ( 2,  "Game 2", "Adventure", "Publisher 2",  DateTime.Now,  49.99m ),
    new  ( 3,  "Game 3", "RPG", "Publisher 3",  DateTime.Now,  69.99m )
];


app.MapGet("/games", () => games);

app.MapGet("/games/{id}", (int id) =>
{
    var game = games.FirstOrDefault(g => g.Id == id);
    return game is not null ? Results.Ok(game) : Results.NotFound();
});

app.Run();
