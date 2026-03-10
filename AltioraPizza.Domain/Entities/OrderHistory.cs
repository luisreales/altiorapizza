using AltioraPizza.Domain.Common;
using AltioraPizza.Domain.Enum;

namespace AltioraPizza.Domain.Entities;

public class OrderHistory : BaseEntity
{
    public int OrderId { get; set; }

    public OrderStatus? OldStatus { get; set; }
    public OrderStatus NewStatus { get; set; }
    public string? Note { get; set; }

    public Order? Order { get; set; }

}