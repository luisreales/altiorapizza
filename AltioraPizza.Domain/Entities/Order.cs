using AltioraPizza.Domain.Common;
using AltioraPizza.Domain.Enum;

namespace AltioraPizza.Domain.Entities;

public class Order : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; } = null;
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public string? IdemppotencyKey { get; set; } = null;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Refund? Refund { get; set; }
    public ICollection<OrderHistory> OrderHistory { get; set; } = new List<OrderHistory>();


}