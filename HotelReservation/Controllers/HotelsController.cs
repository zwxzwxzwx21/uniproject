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

    public async Task<IActionResult> Index()
    {
        var hotels = await _context.Hotels
            .Include(h => h.Rooms)
            .OrderBy(h => h.Name)
            .ToListAsync();

        return View(hotels);
    }
}
