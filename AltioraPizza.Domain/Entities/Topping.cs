using AltioraPizza.Domain.Common;

namespace AltioraPizza.Domain.Entities;

public class Topping : BaseEntity
{
    public string? Name { get; set; } = String.Empty;
    public decimal Price { get; set; }
}