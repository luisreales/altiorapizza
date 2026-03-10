//These are used to display the menu on your website.
namespace AltioraPizza.Application.DTOs.Pizzas;

public record PizzaDto(
    int Id,
    string Name,
    string? Decription,
    decimal BasePrice,
    string? ImageUrl
);