namespace FCG_UsersDomain.Entity;

/// <summary>
/// Registro de atividade do usuário (login, atualização de perfil...).
/// É um log que só cresce, por isso fica no MongoDB.
/// </summary>
public class UserActivity
{
    public string? Id { get; set; }
    public int UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime At { get; set; }
    public Dictionary<string, string> Details { get; set; } = new();
}