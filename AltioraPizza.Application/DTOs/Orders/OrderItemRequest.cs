namespace AltioraPizza.Application.DTOs.Orders;

public record OrderItemRequest(
    int PizzaId,
    int Quantity
);
