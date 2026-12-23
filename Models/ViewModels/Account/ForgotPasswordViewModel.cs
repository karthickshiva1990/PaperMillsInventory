using PaperMillsInventory.Models.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.ViewModels.Account
{
    public class ForgotPasswordViewModel : BaseViewModel
    {
        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = null!;
    }
}
