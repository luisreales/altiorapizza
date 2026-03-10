using AltioraPizza.Domain.Common;

namespace AltioraPizza.Domain.Entities;

public class Customer : BaseEntity
{
    public string? FirstName { get; set; } = null;
    public string? LastName { get; set; } = null;
    public string? Email { get; set; } = null;

    public string? PhoneNumber { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}