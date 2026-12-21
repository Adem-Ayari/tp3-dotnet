using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using tp1.Models;
using tp1.ViewModels;

namespace tp1.Controllers
{
  public class CustomerController : Controller
  {
    private readonly RentalDbContext _db;

    public CustomerController(RentalDbContext db)
    {
      _db = db;
    }

    public async Task<IActionResult> Index()
    {
      var customers = await _db.Customers
          .AsNoTracking()
          .OrderBy(c => c.Name)
          .Select(c => new CustomerListViewModel
          {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            MembershipTypeName = c.MembershipType != null ? c.MembershipType.Name : string.Empty,
            DiscountPercent = c.MembershipType != null ? c.MembershipType.DiscountPercent : 0
          })
          .ToListAsync();

      return View(customers);
    }

    public async Task<IActionResult> Create()
    {
      await LoadMembershipsAsync();
      return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Email,MembershipTypeId")] Customer c)
    {
      if (!ModelState.IsValid)
      {
        ViewBag.Errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        await LoadMembershipsAsync();
        return View(c);
      }

      _db.Customers.Add(c);
      await _db.SaveChangesAsync();
      return RedirectToAction(nameof(Index));
    }

    private async Task LoadMembershipsAsync()
    {
      var memberships = await _db.MembershipTypes
          .AsNoTracking()
          .OrderBy(m => m.Id)
          .ToListAsync();

      ViewBag.Memberships = memberships
          .Select(m => new SelectListItem
          {
            Text = $"{m.Name} ({m.DiscountPercent}%)",
            Value = m.Id.ToString()
          })
          .ToList();
    }
  }
}
