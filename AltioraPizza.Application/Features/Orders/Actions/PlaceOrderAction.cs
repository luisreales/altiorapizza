using AltioraPizza.Application.DTOs.Orders;
using AltioraPizza.Domain.Entities;
using AltioraPizza.Domain.Interfaces;
using AltioraPizza.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AltioraPizza.Application.Features.Orders.Actions;

public class PlaceOrderAction(IAltioraDbContext context, ILogger<PlaceOrderAction> logger)
{
    public async Task<OrderResponse> ExecuteAsync(OrderRequest request, CancellationToken ct)
    {
        //1. Idempotency check
        var existingOrder = await context.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdemppotencyKey == request.IdempotencyKey, ct);

        //validate if not exist 
        if (existingOrder != null)
        {
            logger.LogWarning("Duplicate order attempt detected. Key{Key}", request.IdempotencyKey);
            return new OrderResponse(existingOrder.Id, "Already Processed", existingOrder.TotalAmount, existingOrder.CreatedAt);
        }

        //2 Start Atomic Transaction
        using var transaction = await context.Database.BeginTransactionAsync(ct);
        try
        {
            //3.Price Snapshooting logic
            // We fetch the current prices from the DB to ensure the user isn't sending fake prices
            var pizzaIds = request.Items.Select(i => i.PizzaId).ToList();
            var pizzaPrices = await context.Pizzas
                .Where(p => pizzaIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.BasePrice, ct);

            //4 Map to Domain Entity
            var order = new Order
            {
                CustomerId = request.CustomerId,
                IdemppotencyKey = request.IdempotencyKey,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                Items = request.Items.Select(item => new OrderItem
                {
                    PizzaId = item.PizzaId,
                    Quantity = item.Quantity,
                    UnitPrice = pizzaPrices[item.PizzaId]
                }).ToList()
            };

            //Calculate Total
            order.TotalAmount = order.Items.Sum(x => x.UnitPrice * x.Quantity);

            //5. Save and Log History
            context.Orders.Add(order);

            context.OrderHistory.Add(new OrderHistory
            {
                Order = order,
                NewStatus = OrderStatus.Pending,
                Note = "Order created via web API"
            });

            //6 . Save values db
            await context.SaveChangesAsync(ct);
            //7.confirm commit attomic
            await transaction.CommitAsync(ct);

            // 8. return Response
            return new OrderResponse(
                order.Id,
                "Pending",
                order.TotalAmount,
                order.CreatedAt
            );
        }
        catch (Exception ex)
        {

            await transaction.RollbackAsync(ct);
            logger.LogError(ex, "Failed to place order for customer {Id}", request.CustomerId);
            throw;
        }

    }
}