using AltioraPizza.Domain.Common;

namespace AltioraPizza.Domain.Entities;

public class Pizza : BaseEntity
{
    public string? Name { get; set; } = String.Empty;
    public string? Decription { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public string? ImageUrl { get; set; }
    public ICollection<PizzaTopping> PizzaToppings { get; set; } = new List<PizzaTopping>();

}

