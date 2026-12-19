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

        // Admins see every purchase; everyone else sees only their own
        private IQueryable<Purchase> VisiblePurchases() =>
            User.IsInRole("Admin") ? _context.Purchases : OwnPurchases();

        private IQueryable<Purchase> OwnPurchases()
        {
            var email = (User.Identity?.Name ?? "").ToLower();
            return _context.Purchases.Where(p => p.GuestEmail.ToLower() == email);
        }

        public async Task<IActionResult> Index()
        {
            var purchases = await VisiblePurchases()
                .Include(p => p.PurchaseEvents)
                    .ThenInclude(pe => pe.Event)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            return View(purchases);
        }

        // User purchases
        public async Task<IActionResult> MyPurchases()
        {
            var purchases = await OwnPurchases()
                .Include(p => p.PurchaseEvents)
                    .ThenInclude(pe => pe.Event)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            return View("Index", purchases);
        }

        public async Task<IActionResult> Details(int id)
        {
            var purchase = await VisiblePurchases()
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
            var pe = purchase.PurchaseEvents?.FirstOrDefault();
            var evt = pe == null ? null : await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == pe.EventId);

            if (pe == null || evt == null)
                return RedirectToAction("Index", "Events");

            string? error = null;
            if (pe.Quantity <= 0)
                error = "Quantity must be greater than 0.";
            else if (pe.Quantity > evt.AvailableTickets)
                error = $"Not enough tickets available. Only {evt.AvailableTickets} left.";

            if (error != null)
            {
                // The view needs the event to redraw the form
                pe.Event = evt;
                ModelState.AddModelError("", error);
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

        private Task<List<PurchaseEvent>> OwnTicketsFor(int eventId)
        {
            var email = (User.Identity?.Name ?? "").ToLower();
            return _context.PurchaseEvents
                .Where(pe => pe.EventId == eventId && pe.Purchase.GuestEmail.ToLower() == email)
                .ToListAsync();
        }

        // GET: Rating page
        [HttpGet]
        public async Task<IActionResult> Rate(int eventId)
        {
            var evt = await _context.Events.FindAsync(eventId);
            if (evt == null)
                return NotFound();

            var tickets = await OwnTicketsFor(eventId);
            if (tickets.Count == 0)
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.AlreadyRated = tickets.Any(t => t.HasRated);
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

            var tickets = await OwnTicketsFor(eventId);
            if (tickets.Count == 0)
                return RedirectToAction("AccessDenied", "Account");

            if (tickets.Any(t => t.HasRated))
                return RedirectToAction(nameof(Rate), new { eventId });

            if (rating < 1 || rating > 5)
            {
                ModelState.AddModelError("", "Rating must be between 1 and 5.");
                return View(evt);
            }

            double total = evt.AverageRating * evt.RatingCount + rating;
            evt.RatingCount++;
            evt.AverageRating = total / evt.RatingCount;
            tickets.ForEach(t => t.HasRated = true);

            await _context.SaveChangesAsync();

            return RedirectToAction("MyPurchases");
        }
    }
}
