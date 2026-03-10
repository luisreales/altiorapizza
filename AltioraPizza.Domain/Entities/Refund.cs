using AltioraPizza.Domain.Common;

namespace AltioraPizza.Domain.Entities;

public class Refund : BaseEntity
{
    public int OrderId { get; set; }
    public Order? Order { get; set; } = null;
    public decimal Amount { get; set; }

    public string? Reason { get; set; } = string.Empty;
    public string? TransactionReference { get; set; } = string.Empty;
}