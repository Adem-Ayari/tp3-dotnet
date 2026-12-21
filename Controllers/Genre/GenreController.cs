using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tp1.Models;

namespace tp1.Controllers
{
  public class GenreController : Controller
  {
    private readonly ApplicationDbContext _db;

    public GenreController(ApplicationDbContext db)
    {
      _db = db;
    }

    public async Task<IActionResult> Index()
    {
      var genres = await _db.Genres
          .AsNoTracking()
          .OrderBy(g => g.Name)
          .ToListAsync();
      return View(genres);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
      if (!ModelState.IsValid)
      {
        return View(genre);
      }

      _db.Genres.Add(genre);
      await _db.SaveChangesAsync();
      return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
      var hasMovies = await _db.Movies.AsNoTracking().AnyAsync(m => m.GenreId == id);
      if (hasMovies)
      {
        TempData["GenreError"] = "Impossible de supprimer ce genre car il contient encore des films.";
        return RedirectToAction(nameof(Index));
      }

      var genre = await _db.Genres.FindAsync(id);
      if (genre is not null)
      {
        _db.Genres.Remove(genre);
        await _db.SaveChangesAsync();
        TempData["GenreSuccess"] = "Genre supprimé avec succès.";
      }

      return RedirectToAction(nameof(Index));
    }
  }
}
