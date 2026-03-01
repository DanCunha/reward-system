using Microsoft.Extensions.DependencyInjection;
using RewardSystem.Application.Interfaces;
using RewardSystem.Application.Services;

namespace RewardSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddScoped<IChildService, ChildService>();
        services.AddScoped<IActivityService, ActivityService>();
        services.AddScoped<IRewardService, RewardService>();

        return services;
    }
}
