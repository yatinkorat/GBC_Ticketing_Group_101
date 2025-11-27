using Microsoft.EntityFrameworkCore;
using GBC_Ticketing_Group_101.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace GBC_Ticketing_Group_101.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseEvent> PurchaseEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure many-to-many relationship
            modelBuilder.Entity<PurchaseEvent>()
                .HasKey(pe => new { pe.PurchaseId, pe.EventId });

            modelBuilder.Entity<PurchaseEvent>()
                .HasOne(pe => pe.Purchase)
                .WithMany(p => p.PurchaseEvents)
                .HasForeignKey(pe => pe.PurchaseId);

            modelBuilder.Entity<PurchaseEvent>()
                .HasOne(pe => pe.Event)
                .WithMany(e => e.PurchaseEvents)
                .HasForeignKey(pe => pe.EventId);

            // Seed data for Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Webinar", Description = "Online seminars and educational sessions" },
                new Category { Id = 2, Name = "Concert", Description = "Live music performances" },
                new Category { Id = 3, Name = "Workshop", Description = "Interactive learning sessions" },
                new Category { Id = 4, Name = "Conference", Description = "Professional networking events" }
            );

            // Seed data for Events
            modelBuilder.Entity<Event>().HasData(
                new Event { Id = 1, Title = "Web Development Basics", CategoryId = 1, DateTime = new DateTime(2025, 11, 15, 14, 0, 0, DateTimeKind.Utc), TicketPrice = 29.99m, AvailableTickets = 50 },
                new Event { Id = 2, Title = "Rock Concert Live", CategoryId = 2, DateTime = new DateTime(2025, 11, 20, 19, 0, 0, DateTimeKind.Utc), TicketPrice = 75.00m, AvailableTickets = 200 },
                new Event { Id = 3, Title = "Photography Workshop", CategoryId = 3, DateTime = new DateTime(2025, 11, 18, 10, 0, 0, DateTimeKind.Utc), TicketPrice = 45.00m, AvailableTickets = 3 },
                new Event { Id = 4, Title = "Tech Conference 2025", CategoryId = 4, DateTime = new DateTime(2025, 12, 5, 9, 0, 0, DateTimeKind.Utc), TicketPrice = 150.00m, AvailableTickets = 100 },
                new Event { Id = 5, Title = "Jazz Night", CategoryId = 2, DateTime = new DateTime(2025, 11, 25, 20, 0, 0, DateTimeKind.Utc), TicketPrice = 50.00m, AvailableTickets = 80 }
            );
        }
    }
}