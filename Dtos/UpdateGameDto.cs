namespace Game.Api.Dtos;


public record UpdateGameDto(
    string Name,
    string Genre,
    string Publisher,
    DateTime ReleaseDate,
    decimal Price
);