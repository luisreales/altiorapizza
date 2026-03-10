using Microsoft.Extensions.DependencyInjection;
using AltioraPizza.Application.Features.Orders.Actions;
using AltioraPizza.Application.Features.Pizzas.Queries;
using FluentValidation;

namespace AltioraPizza.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        //Register FluenteValidation
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        // Register Actions (Commands)
        services.AddScoped<PlaceOrderAction>();
        services.AddScoped<ProcessRefundAction>();

        //Register Queries
        services.AddScoped<GetActiveMenuQuery>();

        return services;

    }
}