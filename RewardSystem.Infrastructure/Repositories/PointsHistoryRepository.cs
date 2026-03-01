using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RewardSystem.Core.Entities;
using RewardSystem.Core.Repositories;
using RewardSystem.Infrastructure.Settings;

namespace RewardSystem.Infrastructure.Repositories;

public class PointsHistoryRepository : IPointsHistoryRepository
{
    private readonly IMongoCollection<PointsHistory> _collection;

    public PointsHistoryRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<PointsHistory>("PointsHistory");
    }

    public async Task<PointsHistory> CreateAsync(PointsHistory history)
    {
        await _collection.InsertOneAsync(history);
        return history;
    }

    public async Task<IEnumerable<PointsHistory>> GetByChildIdAsync(string childId)
    {
        return await _collection.Find(x => x.ChildId == childId)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}
