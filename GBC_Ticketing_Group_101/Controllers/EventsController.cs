using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GBC_Ticketing_Group_101.Data;
using GBC_Ticketing_Group_101.Models;

namespace GBC_Ticketing_Group_101.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Events
        public async Task<IActionResult> Index(int? categoryId, string searchString, string sortOrder, DateTime? startDate, DateTime? endDate, string availability)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCategory"] = categoryId;
            ViewData["CurrentSort"] = sortOrder;
            ViewData["TitleSortParm"] = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";

            // Get all categories for dropdown
            ViewBag.Categories = await _context.Categories.ToListAsync();

            var events = _context.Events.Include(e => e.Category).AsQueryable();

            // Filter by category
            if (categoryId.HasValue)
            {
                events = events.Where(e => e.CategoryId == categoryId);
            }

            // Search by title or date
            if (!String.IsNullOrEmpty(searchString))
            {
                events = events.Where(e => e.Title.Contains(searchString));
            }

            // Filter by date range
            if (startDate.HasValue)
            {
                events = events.Where(e => e.DateTime >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                events = events.Where(e => e.DateTime <= endDate.Value);
            }

            // Filter by availability
            if (!String.IsNullOrEmpty(availability))
            {
                if (availability == "available")
                {
                    events = events.Where(e => e.AvailableTickets > 0);
                }
                else if (availability == "soldout")
                {
                    events = events.Where(e => e.AvailableTickets == 0);
                }
            }

            // Sorting
            switch (sortOrder)
            {
                case "title_desc":
                    events = events.OrderByDescending(e => e.Title);
                    break;
                case "Date":
                    events = events.OrderBy(e => e.DateTime);
                    break;
                case "date_desc":
                    events = events.OrderByDescending(e => e.DateTime);
                    break;
                case "Price":
                    events = events.OrderBy(e => e.TicketPrice);
                    break;
                case "price_desc":
                    events = events.OrderByDescending(e => e.TicketPrice);
                    break;
                default:
                    events = events.OrderBy(e => e.Title);
                    break;
            }

            return View(await events.ToListAsync());
        }

        // GET: Events/Overview
        public async Task<IActionResult> Overview()
        {
            var totalEvents = await _context.Events.CountAsync();
            var totalCategories = await _context.Categories.CountAsync();
            var lowTicketEvents = await _context.Events.Where(e => e.AvailableTickets < 5 && e.AvailableTickets > 0).ToListAsync();

            ViewBag.TotalEvents = totalEvents;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.LowTicketEvents = lowTicketEvents;

            return View();
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,DateTime,TicketPrice,AvailableTickets,CategoryId")] Event eventModel)
        {
            if (ModelState.IsValid)
            {
                // Ensure DateTime is UTC
                eventModel.DateTime = DateTime.SpecifyKind(eventModel.DateTime, DateTimeKind.Utc);
                
                _context.Add(eventModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", eventModel.CategoryId);
            return View(eventModel);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventModel = await _context.Events.FindAsync(id);
            if (eventModel == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", eventModel.CategoryId);
            return View(eventModel);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,DateTime,TicketPrice,AvailableTickets,CategoryId")] Event eventModel)
        {
            if (id != eventModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Ensure DateTime is UTC
                    eventModel.DateTime = DateTime.SpecifyKind(eventModel.DateTime, DateTimeKind.Utc);
                    
                    _context.Update(eventModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(eventModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", eventModel.CategoryId);
            return View(eventModel);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventModel = await _context.Events
                .Include(e => e.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (eventModel == null)
            {
                return NotFound();
            }

            return View(eventModel);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventModel = await _context.Events.FindAsync(id);
            if (eventModel != null)
            {
                _context.Events.Remove(eventModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}