using FCG_UsersDomain.Entity;
using FCG_UsersDomain.Interfaces;
using MongoDB.Driver;

namespace FCG_UsersInfrastructure.Mongo;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly IMongoCollection<UserProfile> _profiles;

    public UserProfileRepository(MongoContext context)
    {
        _profiles = context.Profiles;
    }

    public async Task<UserProfile?> GetByUserIdAsync(int userId)
    {
        return await _profiles.Find(p => p.UserId == userId).FirstOrDefaultAsync();
    }

    public async Task UpsertAsync(UserProfile profile)
    {
        var filter = Builders<UserProfile>.Filter.Eq(p => p.UserId, profile.UserId);

        // Atualiza só os campos do perfil. Se não existir documento, cria um.
        var update = Builders<UserProfile>.Update
            .Set(p => p.FavoriteGenres, profile.FavoriteGenres)
            .Set(p => p.Preferences, profile.Preferences)
            .Set(p => p.UpdatedAt, DateTime.UtcNow);

        await _profiles.UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = true });
    }
}