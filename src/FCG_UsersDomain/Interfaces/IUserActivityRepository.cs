using FCG_UsersDomain.Entity;

namespace FCG_UsersDomain.Interfaces;

public interface IUserActivityRepository
{
    Task AddAsync(UserActivity activity);
    Task<IReadOnlyList<UserActivity>> GetRecentByUserIdAsync(int userId, int limit = 20);
}