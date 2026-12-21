using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using tp1.Models;

public class ApplicationDbContext : DbContext
{
  public const string ConnectionString = "Data Source=CinemaDb.db";

  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

  public DbSet<Movie> Movies => Set<Movie>();
  public DbSet<Genre> Genres => Set<Genre>();

  protected override void OnConfiguring(DbContextOptionsBuilder options)
  {
    if (!options.IsConfigured)
    {
      options.UseSqlite(ConnectionString);
    }
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Movie>(entity =>
    {
      entity.HasOne(m => m.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    });

    var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
    if (File.Exists(path))
    {
      var genres = JsonSerializer.Deserialize<List<Genre>>(
          File.ReadAllText(path),
          new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
          ?? new List<Genre>();

      modelBuilder.Entity<Genre>().HasData(genres);
    }

    modelBuilder.Entity<Movie>().HasData(
        new Movie { Id = 1, Name = "Inception", GenreId = 4, IsAvailable = true },
        new Movie { Id = 2, Name = "Gladiator", GenreId = 1, IsAvailable = true },
        new Movie { Id = 3, Name = "Interstellar", GenreId = 4, IsAvailable = true },
        new Movie { Id = 4, Name = "The Dark Knight", GenreId = 1, IsAvailable = true }
    );
  }
}

public class RentalDbContext : DbContext
{
  public const string ConnectionString = "Data Source=RentalDb";

  public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { }

  public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
  public DbSet<Customer> Customers => Set<Customer>();
  public DbSet<Rental> Rentals => Set<Rental>();

  protected override void OnConfiguring(DbContextOptionsBuilder options)
  {
    if (!options.IsConfigured)
    {
      options.UseSqlite(ConnectionString);
    }
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Customer>(entity =>
    {
      entity.HasOne(c => c.MembershipType)
            .WithMany(m => m.Customers)
            .HasForeignKey(c => c.MembershipTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    });

    modelBuilder.Entity<Rental>(entity =>
    {
      entity.HasKey(r => r.RentalId);
      entity.HasOne(r => r.Customer)
            .WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    });

    modelBuilder.Entity<MembershipType>().HasData(
        new MembershipType { Id = 1, Name = "Standard", DiscountPercent = 0 },
        new MembershipType { Id = 2, Name = "Premium", DiscountPercent = 10 },
        new MembershipType { Id = 3, Name = "Gold", DiscountPercent = 20 }
    );

    modelBuilder.Entity<Customer>().HasData(
        new Customer { Id = 1, Name = "Amal Ben Salah", Email = "amal@example.com", MembershipTypeId = 2 },
        new Customer { Id = 2, Name = "Youssef Trabelsi", Email = "youssef@example.com", MembershipTypeId = 1 }
    );
  }
}
