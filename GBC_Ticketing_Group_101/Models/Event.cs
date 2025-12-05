using System.ComponentModel.DataAnnotations;

namespace GBC_Ticketing_Group_101.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; } = "";

        public DateTime DateTime { get; set; }

        [Range(0, 9999)] public int AvailableTickets { get; set; } = 0;

        [Range(0, 99999)]
        public decimal TicketPrice { get; set; }

        [Range(0, 5)]
        public double AverageRating { get; set; } = 0.0;
        public int RatingCount { get; set; } = 0;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public List<PurchaseEvent> PurchaseEvents { get; set; } = new List<PurchaseEvent>();
    }
}