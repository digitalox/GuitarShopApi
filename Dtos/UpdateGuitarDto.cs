namespace GuitarShopApi.Dtos;

public record UpdateGuitarDto(
    string Brand,
    string Model,
    string Type,
    int Year,
    decimal Price,
    string? SerialNumber
);
