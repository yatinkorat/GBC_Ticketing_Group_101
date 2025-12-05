using GBC_Ticketing_Group_101.Data;
using GBC_Ticketing_Group_101.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Ticketing_Group_101.Controllers
{
    [Authorize]
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PurchasesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Admin: view all purchases
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var purchases = await _context.Purchases
                .Include(p => p.PurchaseEvents)
                    .ThenInclude(pe => pe.Event)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            return View(purchases);
        }

        // User purchases
        public async Task<IActionResult> MyPurchases()
        {
            var email = User.Identity?.Name;

            var purchases = await _context.Purchases
                .Include(p => p.PurchaseEvents)
                    .ThenInclude(pe => pe.Event)
                .Where(p => p.GuestEmail == email)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            return View("Index", purchases);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.PurchaseEvents)
                .ThenInclude(pe => pe.Event)
                .ThenInclude(e => e.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null)
                return NotFound();

            return View(purchase);
        }



        // GET: Purchases/Create
        public async Task<IActionResult> Create(int eventId)
        {
            if (eventId <= 0)
                return RedirectToAction("Index", "Events");

            var evt = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (evt == null)
                return NotFound();

            // Build model that the VIEW always expects
            var model = new Purchase
            {
                GuestEmail = User.Identity?.Name ?? "",
                PurchaseEvents = new List<PurchaseEvent>
                {
                    new PurchaseEvent
                    {
                        EventId = evt.Id,
                        Quantity = 1,
                        Event = evt
                    }
                }
            };

            ViewBag.SelectedEvent = evt;

            return View(model);
        }


// POST: Purchases/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Purchase purchase)
        {
            // Ensure list exists
            if (purchase.PurchaseEvents == null || purchase.PurchaseEvents.Count == 0)
            {
                ModelState.AddModelError("", "Please select a valid event.");
                return View(purchase);
            }

            var pe = purchase.PurchaseEvents.First();
            var evt = await _context.Events.FindAsync(pe.EventId);

            if (evt == null)
            {
                ModelState.AddModelError("", "Event not found.");
                return View(purchase);
            }

            if (pe.Quantity <= 0)
            {
                ModelState.AddModelError("", "Quantity must be greater than 0.");
                return View(purchase);
            }

            if (pe.Quantity > evt.AvailableTickets)
            {
                ModelState.AddModelError("", "Not enough tickets available.");
                return View(purchase);
            }

            // reduce tickets
            evt.AvailableTickets -= pe.Quantity;

            purchase.PurchaseDate = DateTime.UtcNow;
            purchase.GuestEmail = User.Identity?.Name ?? purchase.GuestEmail;
            purchase.TotalCost = evt.TicketPrice * pe.Quantity;

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyPurchases");
        }

        // GET: Rating page
        [HttpGet]
        public async Task<IActionResult> Rate(int eventId)
        {
            var evt = await _context.Events.FindAsync(eventId);
            if (evt == null)
                return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var email = User.Identity?.Name;

                var hasPurchase = await _context.Purchases
                    .Include(p => p.PurchaseEvents)
                    .AnyAsync(p => p.GuestEmail == email && p.PurchaseEvents.Any(pe => pe.EventId == eventId));

                if (!hasPurchase)
                    return RedirectToAction("AccessDenied", "Account");
            }

            return View(evt);
        }

        // POST: Save rating
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rate(int eventId, int rating)
        {
            var evt = await _context.Events.FindAsync(eventId);
            if (evt == null)
                return NotFound();

            if (rating < 1 || rating > 5)
            {
                ModelState.AddModelError("", "Rating must be between 1 and 5.");
                return View(evt);
            }

            double total = evt.AverageRating * evt.RatingCount + rating;
            evt.RatingCount++;
            evt.AverageRating = total / evt.RatingCount;

            await _context.SaveChangesAsync();

            return RedirectToAction("MyPurchases");
        }
    }
}
