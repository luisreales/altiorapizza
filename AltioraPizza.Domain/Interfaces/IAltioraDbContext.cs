using AltioraPizza.Domain.Entities;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AltioraPizza.Domain.Interfaces;

public interface IAltioraDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Order> Orders { get; }
    DbSet<Pizza> Pizzas { get; }
    DbSet<Refund> Refunds { get; }
    DbSet<OrderHistory> OrderHistory { get; }

    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken ct);
}