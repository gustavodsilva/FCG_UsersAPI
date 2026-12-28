namespace FCG_UsersInfrastructure.Mongo;

public class MongoSettings
{
    public const string SecaoConfiguracao = "Mongo";

    public string ConnectionString { get; set; } = string.Empty;
    public string Database { get; set; } = "fcg_users";
}