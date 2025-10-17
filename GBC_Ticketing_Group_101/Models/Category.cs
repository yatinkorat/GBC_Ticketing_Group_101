namespace GBC_Ticketing_Group_101.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}