using System.ComponentModel.DataAnnotations;

namespace GBC_Ticketing_Group_101.Models
{
    public class Event
    {
        public int Id { get; set; }
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public DateTime DateTime { get; set; }
        
        [Required]
        [Range(0, 10000)]
        public decimal TicketPrice { get; set; }
        
        [Required]
        [Range(0, 10000)]
        public int AvailableTickets { get; set; }
        
        [Required]
        public int CategoryId { get; set; }
        
        // Navigation properties
        public Category Category { get; set; } = null!;
        public ICollection<PurchaseEvent> PurchaseEvents { get; set; } = new List<PurchaseEvent>();
    }
}