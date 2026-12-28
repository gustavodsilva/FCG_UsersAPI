using FCG_UsersDomain.Entity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

namespace FCG_UsersInfrastructure.Mongo;

/// <summary>
/// Ensina o driver a mapear as entidades do Domain. Fica aqui, e não nas
/// entidades, para o Domain não depender de nada do MongoDB.
/// </summary>
internal static class MongoMappings
{
    private static readonly object Trava = new();
    private static bool _registrado;

    public static void Register()
    {
        lock (Trava)
        {
            if (_registrado)
            {
                return;
            }

            // Id como string no C#, mas guardado como ObjectId no Mongo.
            BsonClassMap.RegisterClassMap<UserProfile>(map =>
            {
                map.AutoMap();
                map.MapIdMember(x => x.Id)
                   .SetSerializer(new StringSerializer(BsonType.ObjectId))
                   .SetIdGenerator(StringObjectIdGenerator.Instance);
            });

            BsonClassMap.RegisterClassMap<UserActivity>(map =>
            {
                map.AutoMap();
                map.MapIdMember(x => x.Id)
                   .SetSerializer(new StringSerializer(BsonType.ObjectId))
                   .SetIdGenerator(StringObjectIdGenerator.Instance);
            });

            _registrado = true;
        }
    }
}