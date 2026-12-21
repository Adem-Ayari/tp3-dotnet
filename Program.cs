using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using tp1.Data;
using tp1.Models;

var builder = WebApplication.CreateBuilder(args);

var catalogConnection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? ApplicationDbContext.ConnectionString;
var rentalConnection = builder.Configuration.GetConnectionString("DefaultConnection2")
    ?? RentalDbContext.ConnectionString;
var mongoConnection = builder.Configuration.GetConnectionString("MongoDb")
    ?? ReviewDb.connectionString;

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
  options.UseSqlite(catalogConnection);
  if (builder.Environment.IsDevelopment())
  {
    options.LogTo(Console.WriteLine, LogLevel.Information);
  }
});

builder.Services.AddDbContext<RentalDbContext>(options =>
{
  options.UseSqlite(rentalConnection);
  if (builder.Environment.IsDevelopment())
  {
    options.LogTo(Console.WriteLine, LogLevel.Information);
  }
});

builder.Services.AddSingleton<IMongoClient>(_ =>
{
  var settings = MongoClientSettings.FromConnectionString(mongoConnection);
  settings.ServerSelectionTimeout = TimeSpan.FromSeconds(3);
  settings.ConnectTimeout = TimeSpan.FromSeconds(3);
  return new MongoClient(settings);
});

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(ReviewDb.dbName));

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IMongoDatabase>().GetCollection<Review>("reviews"));

builder.Services.AddSingleton<ReviewDb>();
builder.Services.AddHostedService<ReviewInitializer>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers();

app.Run();
