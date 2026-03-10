// AltioraPizza.Application/Features/Pizzas/Queries/GetActiveMenuQuery.cs
using AltioraPizza.Application.DTOs.Pizzas;
using AltioraPizza.Domain.Entities;
using AltioraPizza.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AltioraPizza.Application.Features.Pizzas.Queries;

public class GetActiveMenuQuery(IAltioraDbContext context)
{
    public async Task<List<PizzaDto>> ExecuteAsync(CancellationToken ct)
    {
        // Senior Detail: .AsNoTracking() makes Read operations significantly faster
        // because EF Core doesn't need to track changes for these objects.
        return await context.Pizzas
            .AsNoTracking()
            .Where(p => !p.IsDeleted)
            .Select(p => new PizzaDto(
                p.Id,
                p.Name ?? string.Empty,
                p.Decription,
                p.BasePrice,
                p.ImageUrl
            ))
            .ToListAsync(ct);
    }
}