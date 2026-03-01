using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RewardSystem.Core.Entities;
using RewardSystem.Core.Repositories;
using RewardSystem.Infrastructure.Settings;

namespace RewardSystem.Infrastructure.Repositories;

public class RewardRepository : IRewardRepository
{
    private readonly IMongoCollection<Reward> _collection;

    public RewardRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<Reward>("Rewards");
    }

    public async Task<Reward> CreateAsync(Reward reward)
    {
        await _collection.InsertOneAsync(reward);
        return reward;
    }

    public async Task<IEnumerable<Reward>> GetAllAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public async Task<Reward?> GetByIdAsync(string id)
    {
        return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    }
}
