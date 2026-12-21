using MongoDB.Driver;
using tp1.Models;

namespace tp1.Data
{
  public sealed class ReviewInitializer : IHostedService
  {
    private readonly IMongoCollection<Review> _reviews;
    private readonly ILogger<ReviewInitializer> _logger;

    public ReviewInitializer(IMongoDatabase database, ILogger<ReviewInitializer> logger)
    {
      _reviews = database.GetCollection<Review>("reviews");
      _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
      using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      timeoutCts.CancelAfter(TimeSpan.FromSeconds(3));

      try
      {
        var movieIdIndex = new CreateIndexModel<Review>(
            Builders<Review>.IndexKeys.Ascending(r => r.MovieId),
            new CreateIndexOptions { Name = "ix_reviews_movieId" });

        var customerIdIndex = new CreateIndexModel<Review>(
            Builders<Review>.IndexKeys.Ascending(r => r.CustomerId),
            new CreateIndexOptions { Name = "ix_reviews_customerId" });

        await _reviews.Indexes.CreateManyAsync(
            [movieIdIndex, customerIdIndex],
            timeoutCts.Token);

        var hasCatalogReviews = await _reviews.CountDocumentsAsync(
            r => r.MovieId >= 1 && r.MovieId <= 4,
            cancellationToken: timeoutCts.Token) > 0;

        if (!hasCatalogReviews)
        {
          await _reviews.InsertManyAsync(GetSeedReviews(), cancellationToken: timeoutCts.Token);
        }
      }
      catch (Exception ex)
      {
        _logger.LogWarning(ex, "MongoDB non disponible au démarrage : initialisation des avis ignorée.");
      }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static List<Review> GetSeedReviews() =>
    [
        new Review
        {
          ReviewId = 1,
          CustomerId = 1,
          MovieId = 1,
          Rating = 5,
          Comment = "Chef-d'œuvre visuel et scénario brillant.",
          Tags = ["Sci-Fi", "Complexe", "Hans Zimmer"],
          IsSpoiler = false,
          Language = "fr"
        },
        new Review
        {
          ReviewId = 2,
          CustomerId = 2,
          MovieId = 1,
          Rating = 4,
          Comment = "Très bon rythme, la fin avec la toupie laisse réfléchir.",
          Tags = ["Suspense"],
          IsSpoiler = true,
          Language = "fr"
        },
        new Review
        {
          ReviewId = 3,
          CustomerId = 1,
          MovieId = 2,
          Rating = 5,
          Comment = "Epic historical drama with unforgettable performances.",
          Tags = ["Historique", "Épique"],
          Language = "en"
        }
    ];
  }
}
