namespace GBC_Ticketing_Group_101.Models
{
    public class PurchaseEvent
    {
        public int PurchaseId { get; set; }
        public Purchase Purchase { get; set; } = null!;
        
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;
        
        public int Quantity { get; set; }

        // True once the buyer has rated this event
        public bool HasRated { get; set; }
    }
}