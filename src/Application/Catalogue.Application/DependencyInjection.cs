using Catalogue.Application.Behaviors;
using Catalogue.Application.Cqrs;
using Catalogue.Application.Cqrs.Interfaces;
using Catalogue.Application.Cqrs.Validators.Users;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catalogue.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(DependencyInjection).Assembly
            )
        );

        services.AddScoped<IMediatorHandler, MediatorHandler>();
        
        services.AddValidatorsFromAssembly(typeof(CreateUserCommandValidator).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        return services;
    }
}