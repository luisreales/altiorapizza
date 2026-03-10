// AltioraPizza.Application/Features/Orders/Actions/ProcessRefundAction.cs
using AltioraPizza.Domain.Entities;
using AltioraPizza.Domain.Interfaces;
using AltioraPizza.Domain.Enum;
using AltioraPizza.Domain.Exceptions; // Using our custom exceptions!

namespace AltioraPizza.Application.Features.Orders.Actions;

public class ProcessRefundAction(IAltioraDbContext context)
{
    public async Task ExecuteAsync(int orderId, string reason, CancellationToken ct)
    {
        // 1. Fetch Order with its current Status
        var order = await context.Orders.FindAsync([orderId], ct)
            ?? throw new EntityNotFoundException("Order", orderId);

        // 2. Business Rule: Cannot refund an order already Cancelled or Refunded
        if (order.Status == OrderStatus.Refunded || order.Status == OrderStatus.Cancelled)
        {
            throw new InvalidOrderStateException($"Cannot refund order in {order.Status} state.");
        }

        using var transaction = await context.Database.BeginTransactionAsync(ct);

        try
        {
            // 3. Create Refund record
            var refund = new Refund
            {
                OrderId = orderId,
                Amount = order.TotalAmount,
                Reason = reason
            };

            // 4. Update Order Status
            var oldStatus = order.Status;
            order.Status = OrderStatus.Refunded;

            // 5. Audit the change
            context.OrderHistory.Add(new OrderHistory
            {
                OrderId = orderId,
                OldStatus = oldStatus,
                NewStatus = OrderStatus.Refunded,
                Note = $"Refund processed: {reason}"
            });

            context.Refunds.Add(refund);

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}