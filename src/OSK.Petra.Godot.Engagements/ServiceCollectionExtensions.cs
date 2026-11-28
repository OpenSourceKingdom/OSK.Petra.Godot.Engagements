using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Engagements;

namespace OSK.Petra.Godot.Engagements;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGodotEngagements(this IServiceCollection services)
    {
        services.AddEngagementSystem();

        return services;
    }
}
