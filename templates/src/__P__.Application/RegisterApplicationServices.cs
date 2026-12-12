using __P__.Application.Utilities.Mediator;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace __P__.Application;

public static class RegisterApplicationServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddTransient<IMediator, MediatorSimple>();

        // Every public IRequestHandler<,> / IRequestHandler<> in this assembly.
        services.Scan(scan =>
            scan.FromAssembliesOf(typeof(RegisterApplicationServices))
                .AddClasses(c => c.AssignableTo(typeof(IRequestHandler<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
                .AddClasses(c => c.AssignableTo(typeof(IRequestHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
        );

        // Every FluentValidation validator; MediatorSimple runs them before the handler.
        services.AddValidatorsFromAssembly(typeof(RegisterApplicationServices).Assembly);

        return services;
    }
}
