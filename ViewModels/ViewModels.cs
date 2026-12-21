using tp1.Models;

namespace tp1.ViewModels
{
  public class CustomerListViewModel
  {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string MembershipTypeName { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }
  }

  public class MovieIndexViewModel
  {
    public List<Movie> Movies { get; set; } = new();
    public List<Genre> Genres { get; set; } = new();
    public string? Keyword { get; set; }
    public int? SelectedGenreId { get; set; }
    public bool OnlyAvailable { get; set; }
    public string? SortOrder { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / Math.Max(1, PageSize));
  }

  public class MovieDetailsViewModel
  {
    public required Movie Movie { get; set; }
    public List<Review> Reviews { get; set; } = new();
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<Customer> Customers { get; set; } = new();
    public string? MongoWarning { get; set; }
  }

  public class ReviewIndexViewModel
  {
    public List<Review> Reviews { get; set; } = new();
    public Dictionary<int, string> MovieNames { get; set; } = new();
    public Dictionary<int, string> CustomerNames { get; set; } = new();
    public List<Movie> Movies { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();
    public int? SelectedMovieId { get; set; }
    public double? AverageRating { get; set; }
    public string? MongoWarning { get; set; }
  }
}
