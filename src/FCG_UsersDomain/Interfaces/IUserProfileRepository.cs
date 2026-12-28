using FCG_UsersDomain.Entity;

namespace FCG_UsersDomain.Interfaces;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(int userId);
    Task UpsertAsync(UserProfile profile);
}