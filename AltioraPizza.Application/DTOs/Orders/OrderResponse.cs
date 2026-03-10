//This is what the API sends back to confirm the order.
namespace AltioraPizza.Application.DTOs.Orders;

public record OrderResponse(
    int OrderId,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt
);