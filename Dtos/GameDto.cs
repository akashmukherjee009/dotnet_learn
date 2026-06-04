namespace Game.Api.Dtos;

public record GameDto(
    int Id,
    string Name,
    string Genre,
    string Publisher,
    DateTime ReleaseDate,
    decimal Price
);