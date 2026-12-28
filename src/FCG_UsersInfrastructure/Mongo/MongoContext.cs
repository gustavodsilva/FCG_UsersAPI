using FCG_UsersDomain.Entity;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FCG_UsersInfrastructure.Mongo;

/// <summary>
/// Ponto único de acesso às coleções do MongoDB. É registrado como Singleton,
/// porque o MongoClient é thread-safe e feito para ser reaproveitado.
/// </summary>
public class MongoContext
{
    public IMongoCollection<UserProfile> Profiles { get; }
    public IMongoCollection<UserActivity> Activities { get; }

    public MongoContext(IOptions<MongoSettings> options)
    {
        var settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
        {
            throw new InvalidOperationException("A chave 'Mongo:ConnectionString' não foi configurada.");
        }

        MongoMappings.Register();

        var clientSettings = MongoClientSettings.FromConnectionString(settings.ConnectionString);
        clientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(3);
        var client = new MongoClient(clientSettings);
        var database = client.GetDatabase(settings.Database);

        Profiles = database.GetCollection<UserProfile>("user_profiles");
        Activities = database.GetCollection<UserActivity>("user_activities"); // Nome da coleção no MongoDB
    }
}