using System.ComponentModel.DataAnnotations;
using FCG_UsersDomain.Entity;

namespace FCG_UsersDomain.Models.User;

public class UpdateProfileRequest
{
    [MaxLength(10)]
    public List<string> FavoriteGenres { get; set; } = new();

    public UserPreferences Preferences { get; set; } = new();
}

public class ProfileResponse
{
    public List<string> FavoriteGenres { get; set; } = new();
    public UserPreferences Preferences { get; set; } = new();
    public DateTime? UpdatedAt { get; set; }
}

public class MeResponse
{
    public UserResponse User { get; set; } = null!;
    public ProfileResponse Profile { get; set; } = new();
}