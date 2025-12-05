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

            // include Category to avoid null reference in views
            var events = _context.Events
                .Include(e => e.Category)
                .AsQueryable();

            // Filters
            if (categoryId.HasValue)
                events = events.Where(e => e.CategoryId == categoryId);

            if (!String.IsNullOrEmpty(searchString))
                events = events.Where(e => e.Title.Contains(searchString));

            if (startDate.HasValue)
                events = events.Where(e => e.DateTime >= startDate.Value);

            if (endDate.HasValue)
                events = events.Where(e => e.DateTime <= endDate.Value);

            if (!String.IsNullOrEmpty(availability))
            {
                if (availability == "available")
                    events = events.Where(e => e.AvailableTickets > 0);
                else if (availability == "soldout")
                    events = events.Where(e => e.AvailableTickets == 0);
            }

            // Sorting
            events = sortOrder switch
            {
                "title_desc" => events.OrderByDescending(e => e.Title),
                "Date" => events.OrderBy(e => e.DateTime),
                "date_desc" => events.OrderByDescending(e => e.DateTime),
                "Price" => events.OrderBy(e => e.TicketPrice),
                "price_desc" => events.OrderByDescending(e => e.TicketPrice),
                _ => events.OrderBy(e => e.Title),
            };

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
        public async Task<IActionResult> Search(string term)
        {
            var query = _context.Events
                .Include(e => e.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(term))
                query = query.Where(e => e.Title.Contains(term));

            var results = await query.OrderBy(e => e.Title).ToListAsync();
            return PartialView("_EventListPartial", results);
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}
