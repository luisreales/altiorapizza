namespace AltioraPizza.Application.DTOs.Orders;

public record OrderRequest(
    int CustomerId,
    List<OrderItemRequest> Items,
    string IdempotencyKey //Preventing double-billing
);

