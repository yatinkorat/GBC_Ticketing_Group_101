namespace GBC_Ticketing_Group_101.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal TotalCost { get; set; }
        
        // Guest information
        public string GuestName { get; set; } = string.Empty;
        public string GuestEmail { get; set; } = string.Empty;
        
        // Navigation property - many-to-many relationship with events
        public ICollection<PurchaseEvent> PurchaseEvents { get; set; } = new List<PurchaseEvent>();
    }
}