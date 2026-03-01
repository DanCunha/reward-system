using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RewardSystem.Core.Entities;
using RewardSystem.Core.Repositories;
using RewardSystem.Infrastructure.Settings;

namespace RewardSystem.Infrastructure.Repositories;

public class ChildRepository : IChildRepository
{
    private readonly IMongoCollection<Child> _collection;

    public ChildRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<Child>("Children");
    }

    public async Task<Child> CreateAsync(Child child)
    {
        await _collection.InsertOneAsync(child);
        return child;
    }

    public async Task<IEnumerable<Child>> GetAllAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public async Task<Child?> GetByIdAsync(string id)
    {
        return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Child> UpdateAsync(Child child)
    {
        await _collection.ReplaceOneAsync(x => x.Id == child.Id, child);
        return child;
    }
}
