using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RewardSystem.Core.Repositories;
using RewardSystem.Infrastructure.Repositories;
using RewardSystem.Infrastructure.Settings;

namespace RewardSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDbSettings"));

        services.AddScoped<IChildRepository, ChildRepository>();
        services.AddScoped<IActivityRepository, ActivityRepository>();
        services.AddScoped<IRewardRepository, RewardRepository>();
        services.AddScoped<IPointsHistoryRepository, PointsHistoryRepository>();

        return services;
    }
}
