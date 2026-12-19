using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GBC_Ticketing_Group_101.Data;
using GBC_Ticketing_Group_101.Models;
using Microsoft.AspNetCore.Authorization;

namespace GBC_Ticketing_Group_101.Controllers
{
    // Controller-level admin/organizer by default, but individual actions can be AllowAnonymous
    [Authorize(Roles = "Admin,Organizer")]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // PUBLIC: Anyone can view events
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? categoryId, string searchString, string sortOrder, DateTime? startDate, DateTime? endDate, string availability)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCategory"] = categoryId;
            ViewData["CurrentSort"] = sortOrder;
            ViewData["TitleSortParm"] = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";

            ViewBag.Categories = await _context.Categories.ToListAsync();

            var events = FilterEvents(categoryId, searchString, sortOrder, startDate, endDate, availability);

            var list = await events.ToListAsync();

            // Defensive: ensure defaults for view-time
            foreach (var ev in list)
            {
                ev.AverageRating = ev.AverageRating; // leave as-is (set defaults in model)
            }

            return View(list);
        }

        // PUBLIC SUMMARY VIEW
        [AllowAnonymous]
        public async Task<IActionResult> Overview()
        {
            ViewBag.TotalEvents = await _context.Events.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            ViewBag.LowTicketEvents = await _context.Events
                .Where(e => e.AvailableTickets < 5 && e.AvailableTickets > 0)
                .ToListAsync();

            return View();
        }

        // ADMIN: Create Event GET
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // ADMIN: Create Event POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,DateTime,TicketPrice,AvailableTickets,CategoryId")] Event eventModel)
        {
            if (ModelState.IsValid)
            {
                // ensure DateTime is UTC (Postgres expects UTC if using timestamptz)
                eventModel.DateTime = DateTime.SpecifyKind(eventModel.DateTime, DateTimeKind.Utc);

                // Set rating defaults so DB never gets NULL
                eventModel.AverageRating = eventModel.AverageRating; // if model default set, keep it
                eventModel.RatingCount = eventModel.RatingCount;     // ensure not null

                // If nulls are possible, set explicit values:
                if (eventModel.AverageRating == default) eventModel.AverageRating = 0.0;
                if (eventModel.RatingCount == default) eventModel.RatingCount = 0;
                if (string.IsNullOrEmpty(eventModel.Description)) eventModel.Description = "";

                _context.Add(eventModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", eventModel.CategoryId);
            return View(eventModel);
        }

        // ADMIN: Edit GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var eventModel = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventModel == null)
                return NotFound();

            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", eventModel.CategoryId);
            return View(eventModel);
        }

        // ADMIN: Edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,DateTime,TicketPrice,AvailableTickets,CategoryId")] Event eventModel)
        {
            if (id != eventModel.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // IMPORTANT: convert to UTC before saving to Postgres timestamptz
                    eventModel.DateTime = DateTime.SpecifyKind(eventModel.DateTime, DateTimeKind.Utc);

                    // Keep rating fields untouched (we don't want to reset them on edit)
                    var existing = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
                    if (existing != null)
                    {
                        eventModel.AverageRating = existing.AverageRating;
                        eventModel.RatingCount = existing.RatingCount;
                    }
                    else
                    {
                        eventModel.AverageRating = eventModel.AverageRating == default ? 0.0 : eventModel.AverageRating;
                        eventModel.RatingCount = eventModel.RatingCount == default ? 0 : eventModel.RatingCount;
                    }

                    _context.Update(eventModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(eventModel.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", eventModel.CategoryId);
            return View(eventModel);
        }

        // PUBLIC: Event Details
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var eventModel = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (eventModel == null)
                return NotFound();

            return View(eventModel);
        }

        // ADMIN: Delete GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var eventModel = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (eventModel == null)
                return NotFound();

            return View(eventModel);
        }

        // ADMIN: Delete POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventModel = await _context.Events.FindAsync(id);
            if (eventModel != null)
                _context.Events.Remove(eventModel);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Search (Ajax Partial) - returns the partial with event cards
        [AllowAnonymous]
        public async Task<IActionResult> Search(string? term, int? categoryId, string? sortOrder, DateTime? startDate, DateTime? endDate)
        {
            var results = await FilterEvents(categoryId, term, sortOrder, startDate, endDate, null).ToListAsync();
            return PartialView("_EventListPartial", results);
        }

        private IQueryable<Event> FilterEvents(int? categoryId, string? term, string? sortOrder,
            DateTime? startDate, DateTime? endDate, string? availability)
        {
            var events = _context.Events.Include(e => e.Category).AsQueryable();

            if (categoryId.HasValue)
                events = events.Where(e => e.CategoryId == categoryId);

            if (!string.IsNullOrWhiteSpace(term))
            {
                var lowered = term.Trim().ToLower();
                events = events.Where(e => e.Title.ToLower().Contains(lowered));
            }

            // PostgreSQL only accepts UTC dates
            if (startDate.HasValue)
            {
                var from = DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc);
                events = events.Where(e => e.DateTime >= from);
            }
            if (endDate.HasValue)
            {
                var before = DateTime.SpecifyKind(endDate.Value.Date.AddDays(1), DateTimeKind.Utc);
                events = events.Where(e => e.DateTime < before);
            }

            if (availability == "available")
                events = events.Where(e => e.AvailableTickets > 0);
            else if (availability == "soldout")
                events = events.Where(e => e.AvailableTickets == 0);

            return sortOrder switch
            {
                "title_desc" => events.OrderByDescending(e => e.Title),
                "Date" => events.OrderBy(e => e.DateTime),
                "date_desc" => events.OrderByDescending(e => e.DateTime),
                "Price" => events.OrderBy(e => e.TicketPrice),
                "price_desc" => events.OrderByDescending(e => e.TicketPrice),
                _ => events.OrderBy(e => e.Title),
            };
        }

        // Analytics page and the data behind its charts (Admin/Organizer only)
        public IActionResult MyAnalytics() => View();

        public async Task<IActionResult> TicketSalesByCategory()
        {
            var sales = await _context.PurchaseEvents
                .Select(pe => new { Category = pe.Event.Category!.Name, pe.Quantity })
                .ToListAsync();

            return Json(sales.GroupBy(s => s.Category ?? "Uncategorized")
                .Select(g => new { category = g.Key, ticketsSold = g.Sum(s => s.Quantity) }));
        }

        public async Task<IActionResult> RevenuePerMonth()
        {
            var purchases = await _context.Purchases
                .Select(p => new { p.PurchaseDate, p.TotalCost })
                .ToListAsync();

            return Json(purchases.GroupBy(p => new { p.PurchaseDate.Year, p.PurchaseDate.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new { label = $"{g.Key.Year}-{g.Key.Month:00}", revenue = g.Sum(p => p.TotalCost) }));
        }

        public async Task<IActionResult> TopEvents()
        {
            var sales = await _context.PurchaseEvents
                .Select(pe => new { pe.EventId, pe.Event.Title, pe.Quantity })
                .ToListAsync();

            return Json(sales.GroupBy(s => new { s.EventId, s.Title })
                .Select(g => new { title = g.Key.Title, ticketsSold = g.Sum(s => s.Quantity) })
                .OrderByDescending(x => x.ticketsSold)
                .Take(5));
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}
