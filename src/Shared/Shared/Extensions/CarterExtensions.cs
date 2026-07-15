

using Carter;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Shared.Extensions;

public static class CarterExtensions
{
    public static IServiceCollection AddCarterWithAssemblies(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddCarter(configurator: config =>
        {
            foreach (var assembly in assemblies)
            {
                //var modules = assembly.GetTypes()
                //    .Where(t => t.IsAssignableFrom(typeof(ICarterModule))).ToArray();

                var modules = assembly
                   .GetTypes()
                   .Where(t => typeof(ICarterModule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                   .ToArray();

                config.WithModules(modules);
            }
        });
        return services;
    }
}
