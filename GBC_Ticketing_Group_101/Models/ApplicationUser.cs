using Microsoft.AspNetCore.Identity;

namespace GBC_Ticketing_Group_101.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? ProfilePicturePath { get; set; }
        public string? Phone { get; set; }
    }
}