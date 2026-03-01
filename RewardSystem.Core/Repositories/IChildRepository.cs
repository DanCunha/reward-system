using RewardSystem.Core.Entities;

namespace RewardSystem.Core.Repositories;

public interface IChildRepository
{
    Task<Child> CreateAsync(Child child);
    Task<IEnumerable<Child>> GetAllAsync();
    Task<Child?> GetByIdAsync(string id);
    Task<Child> UpdateAsync(Child child);
}
