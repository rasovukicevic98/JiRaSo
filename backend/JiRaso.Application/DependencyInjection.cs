using FluentValidation;
using JiRaso.Application.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace JiRaso.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            // Constrained to TResponse : Result; MediatR skips requests whose response type does not match.
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
