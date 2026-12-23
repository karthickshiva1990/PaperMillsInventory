using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.Entity.Account
{
    public class EmailInformationViewModel
    {

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password required")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Host required")]
        public string Host { get; set; } = null!;
    }
}
