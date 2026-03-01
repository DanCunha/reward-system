using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RewardSystem.Core.Entities;
using RewardSystem.Core.Repositories;
using RewardSystem.Infrastructure.Settings;

namespace RewardSystem.Infrastructure.Repositories;

public class ActivityRepository : IActivityRepository
{
    private readonly IMongoCollection<Activity> _collection;

    public ActivityRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<Activity>("Activities");
    }

    public async Task<Activity> CreateAsync(Activity activity)
    {
        await _collection.InsertOneAsync(activity);
        return activity;
    }

    public async Task<Activity?> GetByIdAsync(string id)
    {
        return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Activity> UpdateAsync(Activity activity)
    {
        await _collection.ReplaceOneAsync(x => x.Id == activity.Id, activity);
        return activity;
    }
}
