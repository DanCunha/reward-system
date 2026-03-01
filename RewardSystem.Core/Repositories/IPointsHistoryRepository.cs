using RewardSystem.Core.Entities;

namespace RewardSystem.Core.Repositories;

public interface IPointsHistoryRepository
{
    Task<PointsHistory> CreateAsync(PointsHistory history);
    Task<IEnumerable<PointsHistory>> GetByChildIdAsync(string childId);
}
