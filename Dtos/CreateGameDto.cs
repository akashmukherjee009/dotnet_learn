namespace Game.Api.Dtos;


public record CreateGameDto(
    string Name,
    string Genre,
    string Publisher,
    DateTime ReleaseDate,
    decimal Price
);