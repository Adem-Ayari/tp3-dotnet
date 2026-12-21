using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using tp1.Data;
using tp1.Models;
using tp1.ViewModels;

namespace tp1.Controllers
{
  public class ReviewController : Controller
  {
    private readonly ReviewDb _reviewDb;
    private readonly ApplicationDbContext _db;
    private readonly RentalDbContext _rentalDb;

    public ReviewController(ReviewDb reviewDb, ApplicationDbContext db, RentalDbContext rentalDb)
    {
      _reviewDb = reviewDb;
      _db = db;
      _rentalDb = rentalDb;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? movieId)
    {
      var movies = await _db.Movies
          .AsNoTracking()
          .OrderBy(m => m.Name)
          .ToListAsync();

      var customers = await _rentalDb.Customers
          .AsNoTracking()
          .OrderBy(c => c.Name)
          .ToListAsync();

      List<Review> reviews = new();
      double? averageRating = null;
      string? mongoWarning = null;

      try
      {
        var filter = movieId.HasValue
            ? Builders<Review>.Filter.Eq(r => r.MovieId, movieId.Value)
            : Builders<Review>.Filter.Empty;

        reviews = await _reviewDb.Reviews
            .Find(filter)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();

        if (reviews.Count > 0)
        {
          averageRating = Math.Round(reviews.Average(r => r.Rating), 2);
        }
      }
      catch (Exception)
      {
        mongoWarning = "Service d'avis MongoDB indisponible pour le moment.";
      }

      var vm = new ReviewIndexViewModel
      {
        Reviews = reviews,
        Movies = movies,
        Customers = customers,
        MovieNames = movies.ToDictionary(m => m.Id, m => m.Name),
        CustomerNames = customers.ToDictionary(c => c.Id, c => c.Name),
        SelectedMovieId = movieId,
        AverageRating = averageRating,
        MongoWarning = mongoWarning
      };

      return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int movieId,
        int customerId,
        int rating,
        string? comment,
        string? tags,
        bool isSpoiler = false,
        string? language = null,
        bool returnToReviews = false)
    {
      if (rating < 1 || rating > 5)
      {
        TempData["ReviewError"] = "La note doit être comprise entre 1 et 5.";
        return returnToReviews
            ? RedirectToAction(nameof(Index), new { movieId })
            : RedirectToAction("Details", "Movie", new { id = movieId });
      }

      var tagList = string.IsNullOrWhiteSpace(tags)
          ? null
          : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

      var review = new Review
      {
        MovieId = movieId,
        CustomerId = customerId,
        Rating = rating,
        Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
        Tags = tagList,
        IsSpoiler = isSpoiler ? true : null,
        Language = string.IsNullOrWhiteSpace(language) ? null : language.Trim(),
        CreatedAt = DateTime.UtcNow
      };

      try
      {
        await _reviewDb.Reviews.InsertOneAsync(review);
        TempData["ReviewSuccess"] = "Avis enregistré avec succès !";
      }
      catch (Exception)
      {
        TempData["ReviewError"] = "Impossible d'enregistrer l'avis : MongoDB est indisponible.";
      }

      return returnToReviews
          ? RedirectToAction(nameof(Index), new { movieId })
          : RedirectToAction("Details", "Movie", new { id = movieId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id, int? movieId)
    {
      try
      {
        FilterDefinition<Review> filter;
        if (ObjectId.TryParse(id, out var oid))
        {
          filter = Builders<Review>.Filter.Eq("_id", oid);
        }
        else if (int.TryParse(id, out var intId))
        {
          filter = Builders<Review>.Filter.Eq("_id", intId);
        }
        else
        {
          filter = Builders<Review>.Filter.Eq("_id", id);
        }

        await _reviewDb.Reviews.DeleteOneAsync(filter);
        TempData["ReviewSuccess"] = "Avis supprimé.";
      }
      catch (Exception)
      {
        TempData["ReviewError"] = "Impossible de supprimer l'avis.";
      }

      return RedirectToAction(nameof(Index), new { movieId });
    }
  }
}
