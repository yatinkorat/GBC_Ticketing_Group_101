using System.ComponentModel.DataAnnotations;

namespace GBC_Ticketing_Group_101.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}