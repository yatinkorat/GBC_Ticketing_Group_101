using System.ComponentModel.DataAnnotations;

namespace GBC_Ticketing_Group_101.ViewModels
{
    public class ConfirmEmailViewModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;
    }
}