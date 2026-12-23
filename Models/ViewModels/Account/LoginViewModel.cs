using PaperMillsInventory.Models.ViewModels.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.ViewModels.Account
{
    public class LoginViewModel : BaseViewModel
    {
        [Display(Name = "Email address")]
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }

    public class ResetPasswordViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "OTP is required")]
        [Display(Name = "OTP")]
        public string OTP { get; set; } = null!;

        [Required(ErrorMessage = "Password required")]
        public string Password { get; set; } = null!;

        [NotMapped]
        [Required(ErrorMessage = "Confirm Password required")]
        [CompareAttribute("Password", ErrorMessage = "Password doesn't match.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
