using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GBC_Ticketing_Group_101.Data;
using GBC_Ticketing_Group_101.Models;

namespace GBC_Ticketing_Group_101.Controllers
{
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchasesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Purchases
        public async Task<IActionResult> Index()
        {
            var purchases = await _context.Purchases
                .Include(p => p.PurchaseEvents)
                .ThenInclude(pe => pe.Event)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            return View(purchases);
        }

        // GET: Purchases/Create
        public async Task<IActionResult> Create(int? eventId)
        {
            if (eventId == null)
            {
                // Show all available events
                ViewBag.Events = await _context.Events
                    .Include(e => e.Category)
                    .Where(e => e.AvailableTickets > 0)
                    .ToListAsync();
                return View();
            }

            // Pre-select specific event
            var selectedEvent = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (selectedEvent == null || selectedEvent.AvailableTickets == 0)
            {
                return NotFound();
            }

            ViewBag.SelectedEvent = selectedEvent;
            return View();
        }

        // POST: Purchases/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string guestName, string guestEmail, int eventId, int quantity)
        {
            if (string.IsNullOrEmpty(guestName) || string.IsNullOrEmpty(guestEmail) || quantity <= 0)
            {
                ModelState.AddModelError("", "Please fill in all required fields.");
                ViewBag.Events = await _context.Events
                    .Include(e => e.Category)
                    .Where(e => e.AvailableTickets > 0)
                    .ToListAsync();
                return View();
            }

            var selectedEvent = await _context.Events.FindAsync(eventId);
            if (selectedEvent == null)
            {
                return NotFound();
            }

            // Check availability
            if (selectedEvent.AvailableTickets < quantity)
            {
                ModelState.AddModelError("", $"Only {selectedEvent.AvailableTickets} tickets available.");
                ViewBag.Events = await _context.Events
                    .Include(e => e.Category)
                    .Where(e => e.AvailableTickets > 0)
                    .ToListAsync();
                ViewBag.SelectedEvent = selectedEvent;
                return View();
            }

            // Create purchase
            var purchase = new Purchase
            {
                GuestName = guestName,
                GuestEmail = guestEmail,
                PurchaseDate = DateTime.UtcNow,
                TotalCost = selectedEvent.TicketPrice * quantity
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            // Create purchase-event relationship
            var purchaseEvent = new PurchaseEvent
            {
                PurchaseId = purchase.Id,
                EventId = eventId,
                Quantity = quantity
            };

            _context.PurchaseEvents.Add(purchaseEvent);

            // Update available tickets
            selectedEvent.AvailableTickets -= quantity;
            _context.Update(selectedEvent);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Confirmation), new { id = purchase.Id });
        }

        // GET: Purchases/Confirmation/5
        public async Task<IActionResult> Confirmation(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchase = await _context.Purchases
                .Include(p => p.PurchaseEvents)
                .ThenInclude(pe => pe.Event)
                .ThenInclude(e => e.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (purchase == null)
            {
                return NotFound();
            }

            return View(purchase);
        }

        // GET: Purchases/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchase = await _context.Purchases
                .Include(p => p.PurchaseEvents)
                .ThenInclude(pe => pe.Event)
                .ThenInclude(e => e.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (purchase == null)
            {
                return NotFound();
            }

            return View(purchase);
        }
    }
}