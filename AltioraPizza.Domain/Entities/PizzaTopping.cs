using AltioraPizza.Domain.Common;

namespace AltioraPizza.Domain.Entities;

public class PizzaTopping
{
    public int PizzaId { get; set; }
    public Pizza? Pizza { get; set; }
    public int ToppingId { get; set; }
    public Topping? Topping { get; set; }
}