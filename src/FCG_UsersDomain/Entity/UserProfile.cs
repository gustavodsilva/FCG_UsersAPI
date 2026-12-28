namespace FCG_UsersDomain.Entity;

/// <summary>
/// Perfil estendido do usuário, guardado no MongoDB.
/// O cadastro (login, senha, perfil Admin) continua no SQL Server.
/// </summary>
public class UserProfile
{
    public string? Id { get; set; }
    public int UserId { get; set; }
    public List<string> FavoriteGenres { get; set; } = new();
    public UserPreferences Preferences { get; set; } = new();
    public DateTime UpdatedAt { get; set; }
}

public class UserPreferences
{
    public string Language { get; set; } = "pt-BR";
    public bool Newsletter { get; set; }
}