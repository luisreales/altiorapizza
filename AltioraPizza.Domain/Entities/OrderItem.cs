using AltioraPizza.Domain.Common;

namespace AltioraPizza.Domain.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int PizzaId { get; set; }
    public Pizza? Pizza { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; } // Historic price snapshot
}
