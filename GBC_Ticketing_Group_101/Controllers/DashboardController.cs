using System;
using System.Linq;
using System.Threading.Tasks;
using GBC_Ticketing_Group_101.Data;
using GBC_Ticketing_Group_101.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Ticketing_Group_101.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var now = DateTime.UtcNow;

            var purchases = await _context.Purchases
                .Include(p => p.PurchaseEvents)
                    .ThenInclude(pe => pe.Event)
                .ToListAsync();

            var myTickets = purchases
                .Where(p => p.GuestEmail == user.Email)
                .SelectMany(p => p.PurchaseEvents)
                .Where(pe => pe.Event.DateTime >= now)
                .Select(pe => pe.Event)
                .Distinct()
                .ToList();

            var myHistory = purchases
                .Where(p => p.GuestEmail == user.Email)
                .SelectMany(p => p.PurchaseEvents)
                .Where(pe => pe.Event.DateTime < now)
                .Select(pe => pe.Event)
                .Distinct()
                .ToList();

            var myEvents = Enumerable.Empty<Event>().ToList();
            if (User.IsInRole("Admin") || User.IsInRole("Organizer"))
            {
                // In this version we show all events; optionally you can filter by organizer if you extend the Event model.
                myEvents = await _context.Events
                    .Include(e => e.PurchaseEvents)
                    .ToListAsync();
            }

            var totalRevenue = myEvents.Sum(e => e.PurchaseEvents.Sum(pe => pe.Purchase.TotalCost));

            var model = new DashboardViewModel
            {
                User = user,
                UpcomingTickets = myTickets,
                PurchaseHistory = myHistory,
                MyEvents = myEvents,
                MyEventsTotalRevenue = totalRevenue
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new ProfileViewModel
            {
                FullName = user.FullName,
                Phone = user.Phone,
                ExistingProfilePicturePath = user.ProfilePicturePath
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model, IFormFile? profilePicture)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var extension = "";
            if (profilePicture != null && profilePicture.Length > 0)
            {
                // Only small image files may be saved under wwwroot
                extension = Path.GetExtension(profilePicture.FileName).ToLowerInvariant();
                string[] allowed = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!allowed.Contains(extension) || profilePicture.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "Please upload a JPG, PNG, GIF or WEBP image up to 2 MB.");
                    model.ExistingProfilePicturePath = user.ProfilePicturePath;
                    return View(model);
                }
            }

            user.FullName = model.FullName;
            user.Phone = model.Phone;

            if (profilePicture != null && profilePicture.Length > 0)
            {
                var uploadsFolder = Path.Combine("wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = $"{Guid.NewGuid()}{extension}"; // never use the uploaded name
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePicture.CopyToAsync(stream);
                }

                user.ProfilePicturePath = "/uploads/" + fileName;
            }

            await _userManager.UpdateAsync(user);

            TempData["ProfileUpdated"] = true;
            return RedirectToAction("Index");
        }
    }

    public class DashboardViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public List<Event> UpcomingTickets { get; set; } = new();
        public List<Event> PurchaseHistory { get; set; } = new();
        public List<Event> MyEvents { get; set; } = new();
        public decimal MyEventsTotalRevenue { get; set; }
    }

    public class ProfileViewModel
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? ExistingProfilePicturePath { get; set; }
    }
}
