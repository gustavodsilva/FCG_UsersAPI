using FCG_UsersDomain.Entity;
using FCG_UsersDomain.Interfaces;
using MongoDB.Driver;

namespace FCG_UsersInfrastructure.Mongo;

public class UserActivityRepository : IUserActivityRepository
{
    private readonly IMongoCollection<UserActivity> _activities;

    public UserActivityRepository(MongoContext context)
    {
        _activities = context.Activities;
    }

    public async Task AddAsync(UserActivity activity)
    {
        if (activity.At == default)
        {
            activity.At = DateTime.UtcNow;
        }

        await _activities.InsertOneAsync(activity);
    }

    public async Task<IReadOnlyList<UserActivity>> GetRecentByUserIdAsync(int userId, int limit = 20)
    {
        return await _activities
            .Find(a => a.UserId == userId)
            .SortByDescending(a => a.At)
            .Limit(limit)
            .ToListAsync();
    }
}