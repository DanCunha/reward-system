using RewardSystem.Core.Entities;

namespace RewardSystem.Core.Repositories;

public interface IActivityRepository
{
    Task<Activity> CreateAsync(Activity activity);
    Task<Activity?> GetByIdAsync(string id);
    Task<Activity> UpdateAsync(Activity activity);
}
