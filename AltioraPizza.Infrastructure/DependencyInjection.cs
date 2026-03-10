// AltioraPizza.Infrastructure/DependencyInjection.cs
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using AltioraPizza.Infrastructure.Data;
using AltioraPizza.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AltioraPizza.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        //Register the DBContext
        services.AddDbContext<AltioraDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
        );

        //Register the interface mapping
        services.AddScoped<IAltioraDbContext>(provider =>
            provider.GetRequiredService<AltioraDbContext>()
        );
        return services;
    }
}