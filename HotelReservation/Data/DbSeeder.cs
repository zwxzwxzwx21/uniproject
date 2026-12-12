using HotelReservation.Models;
using HotelReservation.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        await SeedRolesAsync(services.GetRequiredService<RoleManager<IdentityRole>>());
        await SeedUsersAsync(services.GetRequiredService<UserManager<IdentityUser>>());
        await SeedHotelsAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedUsersAsync(UserManager<IdentityUser> userManager)
    {
        await CreateUserAsync(userManager, "admin@hotel.pl", "Admin123!", AdminRole);
        await CreateUserAsync(userManager, "user@hotel.pl", "User123!", UserRole);
    }

    private static async Task CreateUserAsync(UserManager<IdentityUser> userManager, string email, string password, string role)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }

    private static async Task SeedHotelsAsync(ApplicationDbContext context)
    {
        if (await context.Hotels.AnyAsync())
        {
            return;
        }

        var hotels = new List<Hotel>
        {
            new()
            {
                Name = "Hotel Wawel",
                City = "Kraków",
                Address = "ul. Grodzka 10",
                Stars = 4,
                Description = "Kameralny hotel w samym sercu Starego Miasta.",
                Rooms =
                {
                    new Room { Number = "101", Type = RoomType.Single, Capacity = 1, PricePerNight = 280m },
                    new Room { Number = "102", Type = RoomType.Double, Capacity = 2, PricePerNight = 390m },
                    new Room { Number = "201", Type = RoomType.Suite, Capacity = 4, PricePerNight = 750m }
                }
            },
            new()
            {
                Name = "Bałtyk Resort",
                City = "Gdańsk",
                Address = "ul. Nadmorska 5",
                Stars = 5,
                Description = "Hotel z widokiem na morze, strefą SPA i basenem.",
                Rooms =
                {
                    new Room { Number = "1A", Type = RoomType.Twin, Capacity = 2, PricePerNight = 520m },
                    new Room { Number = "1B", Type = RoomType.Apartment, Capacity = 5, PricePerNight = 1100m }
                }
            },
            new()
            {
                Name = "Stołeczny",
                City = "Warszawa",
                Address = "al. Jerozolimskie 100",
                Stars = 3,
                Description = "Wygodny hotel biznesowy blisko dworca centralnego.",
                Rooms =
                {
                    new Room { Number = "12", Type = RoomType.Single, Capacity = 1, PricePerNight = 220m },
                    new Room { Number = "14", Type = RoomType.Double, Capacity = 2, PricePerNight = 310m }
                }
            }
        };

        context.Hotels.AddRange(hotels);
        await context.SaveChangesAsync();
    }
}
