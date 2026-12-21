using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using tp1.Data;
using tp1.Models;
using tp1.ViewModels;

namespace tp1.Controllers
{
  public class MovieController : Controller
  {
    private readonly ApplicationDbContext _db;
    private readonly RentalDbContext _rentalDb;
    private readonly ReviewDb _reviewDb;

    public MovieController(ApplicationDbContext db, RentalDbContext rentalDb, ReviewDb reviewDb)
    {
      _db = db;
      _rentalDb = rentalDb;
      _reviewDb = reviewDb;
    }

    public async Task<IActionResult> Index(
        string? keyword,
        int? genreId,
        bool onlyAvailable = false,
        string? sortOrder = null,
        int? page = null,
        int? pageSize = null)
    {
      int size = Math.Max(1, pageSize ?? 5);
      int currentPage = Math.Max(1, page ?? 1);

      var query = _db.Movies
          .Include(m => m.Genre)
          .AsNoTracking();

      if (!string.IsNullOrWhiteSpace(keyword))
      {
        var term = keyword.Trim().ToLower();
        query = query.Where(m => m.Name.ToLower().Contains(term));
      }

      if (genreId.HasValue)
      {
        query = query.Where(m => m.GenreId == genreId.Value);
      }

      if (onlyAvailable)
      {
        query = query.Where(m => m.IsAvailable);
      }

      query = sortOrder switch
      {
        "name_desc" or "desc" => query.OrderByDescending(m => m.Name),
        "genre_asc" => query.OrderBy(m => m.Genre != null ? m.Genre.Name : string.Empty).ThenBy(m => m.Name),
        "genre_desc" => query.OrderByDescending(m => m.Genre != null ? m.Genre.Name : string.Empty).ThenBy(m => m.Name),
        _ => query.OrderBy(m => m.Name)
      };

      int totalCount = await query.CountAsync();
      int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / size));
      currentPage = Math.Clamp(currentPage, 1, totalPages);

      var movies = await query
          .Skip((currentPage - 1) * size)
          .Take(size)
          .ToListAsync();

      var genres = await _db.Genres
          .AsNoTracking()
          .OrderBy(g => g.Name)
          .ToListAsync();

      var vm = new MovieIndexViewModel
      {
        Movies = movies,
        Genres = genres,
        Keyword = keyword,
        SelectedGenreId = genreId,
        OnlyAvailable = onlyAvailable,
        SortOrder = sortOrder,
        CurrentPage = currentPage,
        PageSize = size,
        TotalCount = totalCount
      };

      return View(vm);
    }

    [HttpGet]
    [Route("Movie/Details/{id:int}")]
    [Route("Movie/{id:int}/details")]
    public async Task<IActionResult> Details(int id)
    {
      var movie = await _db.Movies
          .Include(m => m.Genre)
          .AsNoTracking()
          .FirstOrDefaultAsync(m => m.Id == id);

      if (movie is null)
      {
        return NotFound();
      }

      var customers = await _rentalDb.Customers
          .AsNoTracking()
          .OrderBy(c => c.Name)
          .ToListAsync();

      List<Review> reviews = new();
      double? averageRating = null;
      int reviewCount = 0;
      string? mongoWarning = null;

      try
      {
        reviews = await _reviewDb.Reviews
            .Find(r => r.MovieId == id)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();

        reviewCount = reviews.Count;
        if (reviewCount > 0)
        {
          averageRating = Math.Round(reviews.Average(r => r.Rating), 2);
        }
      }
      catch (Exception)
      {
        mongoWarning = "Service d'avis MongoDB indisponible pour le moment.";
      }

      var vm = new MovieDetailsViewModel
      {
        Movie = movie,
        Reviews = reviews,
        AverageRating = averageRating,
        ReviewCount = reviewCount,
        Customers = customers,
        MongoWarning = mongoWarning
      };

      return View(vm);
    }

    public async Task<IActionResult> Create()
    {
      await LoadGenresAsync();
      return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
      if (!ModelState.IsValid)
      {
        await LoadGenresAsync();
        return View(movie);
      }

      movie.IsAvailable = true;
      _db.Movies.Add(movie);
      await _db.SaveChangesAsync();
      return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
      var movie = await _db.Movies.FindAsync(id);
      if (movie is null)
      {
        return NotFound();
      }

      await LoadGenresAsync();
      return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId,IsAvailable")] Movie movie)
    {
      if (id != movie.Id)
      {
        return BadRequest();
      }

      if (!ModelState.IsValid)
      {
        await LoadGenresAsync();
        return View(movie);
      }

      var existing = await _db.Movies.FindAsync(id);
      if (existing is null)
      {
        return NotFound();
      }

      existing.Name = movie.Name;
      existing.GenreId = movie.GenreId;
      existing.IsAvailable = movie.IsAvailable;
      await _db.SaveChangesAsync();
      return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
      var movie = await _db.Movies
          .Include(m => m.Genre)
          .AsNoTracking()
          .FirstOrDefaultAsync(m => m.Id == id);

      if (movie is null)
      {
        return NotFound();
      }

      return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var movie = await _db.Movies.FindAsync(id);
      if (movie is not null)
      {
        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync();
      }

      return RedirectToAction(nameof(Index));
    }

    [HttpGet("/Movie/Released/{year}/{month?}")]
    public IActionResult Released(int year, int? month)
    {
      if (year.ToString().Length != 4)
      {
        return Content("Error");
      }
      if (month is < 1 or > 12)
      {
        return Content("Error");
      }
      return Content($"released {year}{(month.HasValue ? "/" + month : "")}");
    }

    private async Task LoadGenresAsync()
    {
      var genres = await _db.Genres
          .AsNoTracking()
          .OrderBy(g => g.Name)
          .ToListAsync();

      ViewBag.Genres = genres
          .Select(g => new SelectListItem
          {
            Text = g.Name,
            Value = g.Id.ToString()
          })
          .ToList();
    }
  }
}
