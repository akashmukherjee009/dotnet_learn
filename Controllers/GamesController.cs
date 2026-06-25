using Microsoft.AspNetCore.Mvc;
using Game.Api.Dtos;

namespace Game.Api.Controllers;

[ApiController]
[Route("games")]
public class GamesController : ControllerBase
{
    // Temporary in-memory list
    private static readonly List<GameDto> games =
    [
        new GameDto(
            1,
            "Game 1",
            "Action",
            "Publisher 1",
            DateTime.Now,
            59.99m
        ),

        new GameDto(
            2,
            "Game 2",
            "Adventure",
            "Publisher 2",
            DateTime.Now,
            49.99m
        ),

        new GameDto(
            3,
            "Game 3",
            "RPG",
            "Publisher 3",
            DateTime.Now,
            69.99m
        )
    ];

    // GET: /games
    [HttpGet]
    public ActionResult<IEnumerable<GameDto>> GetGames()
    {
        return Ok(games);
    }

    // GET: /games/1
    [HttpGet("{id}")]
    public ActionResult<GameDto> GetGame(int id)
    {
        var game = games.FirstOrDefault(g => g.Id == id);

        if (game == null)
        {
            return NotFound();
        }

        return Ok(game);
    }

    // POST: /games
    [HttpPost]
    public ActionResult<GameDto> CreateGame(CreateGameDto newGame)
    {
        var game = new GameDto(
            Id: games.Max(g => g.Id) + 1,
            Name: newGame.Name,
            Genre: newGame.Genre,
            Publisher: newGame.Publisher,
            ReleaseDate: newGame.ReleaseDate,
            Price: newGame.Price
        );

        games.Add(game);

        return CreatedAtAction(
            nameof(GetGame),
            new { id = game.Id },
            game
        );
    }

    // PUT: /games/1
    [HttpPut("{id}")]
    public IActionResult UpdateGame(int id, UpdateGameDto updatedGame)
    {
        var index = games.FindIndex(g => g.Id == id);

        if (index == -1)
        {
            return NotFound();
        }

        games[index] = new GameDto(
            Id: id,
            Name: updatedGame.Name,
            Genre: updatedGame.Genre,
            Publisher: updatedGame.Publisher,
            ReleaseDate: updatedGame.ReleaseDate,
            Price: updatedGame.Price
        );

        return NoContent();
    }

    // DELETE: /games/1
    [HttpDelete("{id}")]
    public IActionResult DeleteGame(int id)
    {
        var game = games.FirstOrDefault(g => g.Id == id);

        if (game == null)
        {
            return NotFound();
        }

        games.Remove(game);

        return NoContent();
    }
}