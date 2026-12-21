using MongoDB.Bson;
using MongoDB.Driver;
using tp1.Models;

namespace tp1.Data
{
  public sealed class ReviewDb
  {

    public const string connectionString = "mongodb://localhost:27017";
    public const string dbName = "reviews";

    private readonly IMongoDatabase _database;

    public ReviewDb(IMongoClient client, string databaseName = dbName)
    {
      _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<Review> Reviews => _database.GetCollection<Review>("reviews");
  }
}
