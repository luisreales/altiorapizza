using AltioraPizza.Domain.Entities;
using AltioraPizza.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AltioraPizza.Infrastructure.Data;

/// <summary>
/// Main database context for the Altiora Pizza application.
/// Inherits from DbContext (Entity Framework Core) and implements IAltioraDbContext.
/// This class manages all database operations and entity configurations.
/// </summary>
public class AltioraDbContext(DbContextOptions<AltioraDbContext> options) : DbContext(options), IAltioraDbContext
{
    // DbSet properties represent tables in the database
    // Each DbSet allows querying and saving instances of the corresponding entity type

    /// <summary>
    /// Represents the Customers table - stores customer information
    /// </summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>
    /// Represents the Orders table - stores pizza order records
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Represents the Pizzas table - stores pizza product definitions
    /// </summary>
    public DbSet<Pizza> Pizzas => Set<Pizza>();

    /// <summary>
    /// Represents the Refunds table - stores refund information for orders
    /// </summary>
    public DbSet<Refund> Refunds => Set<Refund>();

    /// <summary>
    /// Represents the OrderHistory table - tracks status changes and modifications to orders
    /// </summary>
    public DbSet<OrderHistory> OrderHistory => Set<OrderHistory>();

    /// <summary>
    /// Represents the PizzaTopping join table - stores the many-to-many relationship between Pizzas and Toppings
    /// </summary>
    public DbSet<PizzaTopping> PizzaToppings => Set<PizzaTopping>();

    /// <summary>
    /// Represents the Toppings table - stores available pizza toppings
    /// </summary>
    public DbSet<Topping> Toppings => Set<Topping>();

    /// <summary>
    /// Represents the OrderItem table - stores itemized pizzas included in each order
    /// </summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <summary>
    /// Configures the database schema and applies constraints using Fluent API.
    /// This method is called by EF Core when the model is being created.
    /// Used to define indexes, relationships, precision, and other database-level constraints.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ============================================
        // ORDER CONFIGURATIONS
        // ============================================

        // Creates a unique index on IdemppotencyKey to prevent duplicate order submissions
        // Idempotency keys ensure that retrying a request doesn't create duplicate orders
        modelBuilder.Entity<Order>().HasIndex(o => o.IdemppotencyKey).IsUnique();

        // Sets decimal precision for TotalAmount (18 digits total, 2 after decimal point)
        // Example: 9999999999999999.99 - prevents rounding errors in financial calculations
        modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);

        // ============================================
        // REFUND CONFIGURATIONS
        // ============================================

        // Creates a unique index on OrderId in Refunds table
        // Ensures each order can only have one refund (one-to-one relationship)
        modelBuilder.Entity<Refund>().HasIndex(r => r.OrderId).IsUnique();

        // ============================================
        // PIZZA CONFIGURATIONS
        // ============================================

        // Global query filter - automatically excludes soft-deleted pizzas from all queries
        // Soft delete means IsDeleted = true instead of physically removing the record
        // This preserves historical data while hiding deleted items from normal queries
        modelBuilder.Entity<Pizza>().HasQueryFilter(p => !p.IsDeleted);

        // Matching filters for required relationships that point to Pizza.
        // This prevents returning dependents whose parent Pizza is filtered out.
        modelBuilder.Entity<OrderItem>().HasQueryFilter(oi => !oi.Pizza!.IsDeleted);
        modelBuilder.Entity<PizzaTopping>().HasQueryFilter(pt => !pt.Pizza!.IsDeleted);

        // Explicit decimal precision to avoid SQL Server truncation warnings.
        modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Pizza>().Property(p => p.BasePrice).HasPrecision(18, 2);
        modelBuilder.Entity<Refund>().Property(r => r.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Topping>().Property(t => t.Price).HasPrecision(18, 2);

        // ============================================
        // CUSTOMER CONFIGURATIONS
        // ============================================

        modelBuilder.Entity<Customer>(entity =>
        {
            // Unique index on Email prevents duplicate email addresses
            // Critical for user authentication and preventing account conflicts
            entity.HasIndex(c => c.Email).IsUnique();

            // FirstName: maximum 50 characters, cannot be null
            // Prevents excessively long names and ensures data integrity
            entity.Property(c => c.FirstName).HasMaxLength(50).IsRequired();

            // LastName: maximum 50 characters, cannot be null
            entity.Property(c => c.LastName).HasMaxLength(50).IsRequired();
        });

        // ============================================
        // ORDER HISTORY CONFIGURATIONS
        // ============================================

        modelBuilder.Entity<OrderHistory>(entity =>
        {
            // Configures one-to-many relationship between Order and OrderHistory
            // - One Order can have many OrderHistory records (status changes over time)
            // - Each OrderHistory belongs to one Order (through OrderId foreign key)
            // - Cascade delete: when an Order is deleted, all its OrderHistory records are also deleted
            entity.HasOne(oh => oh.Order)           // OrderHistory has one Order
                  .WithMany(o => o.OrderHistory)    // Order has many OrderHistory records
                 .HasForeignKey(oh => oh.OrderId)   // Foreign key is OrderId in OrderHistory table
                 .OnDelete(DeleteBehavior.Cascade); // Delete history when parent order is deleted
        });

        // ============================================
        // PIZZA TOPPING CONFIGURATIONS
        // ============================================

        modelBuilder.Entity<PizzaTopping>(entity =>
        {
            // Composite primary key: (PizzaId, ToppingId)
            // Ensures a pizza can only have one instance of each topping
            entity.HasKey(pt => new { pt.PizzaId, pt.ToppingId });

            // Configure one-to-many relationship: Pizza -> PizzaTopping
            entity.HasOne(pt => pt.Pizza)
                  .WithMany(p => p.PizzaToppings)
                  .HasForeignKey(pt => pt.PizzaId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Configure one-to-many relationship: Topping -> PizzaTopping
            entity.HasOne(pt => pt.Topping)
                  .WithMany()
                  .HasForeignKey(pt => pt.ToppingId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
