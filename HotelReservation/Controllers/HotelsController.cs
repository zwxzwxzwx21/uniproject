using HotelReservation.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Controllers;

public class HotelsController : Controller
{
    private readonly ApplicationDbContext _context;

    public HotelsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? city)
    {
        var query = _context.Hotels.Include(h => h.Rooms).AsQueryable();

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(h => h.City.Contains(city.Trim()));
        }

        ViewData["City"] = city;
        return View(await query.OrderBy(h => h.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var hotel = await _context.Hotels
            .Include(h => h.Rooms)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hotel is null)
        {
            return NotFound();
        }

        return View(hotel);
    }
}
