using RewardSystem.Core.Entities;

namespace RewardSystem.Core.Repositories;

public interface IRewardRepository
{
    Task<Reward> CreateAsync(Reward reward);
    Task<IEnumerable<Reward>> GetAllAsync();
    Task<Reward?> GetByIdAsync(string id);
}
