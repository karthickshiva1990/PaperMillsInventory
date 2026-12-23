using Microsoft.AspNetCore.Mvc.Rendering;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.ViewModels.Account
{
    public class SignUpViewModel : BaseViewModel
    {
        public Guid UserID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(4, ErrorMessage = "Too short Name"), MaxLength(20, ErrorMessage = "Name must be less than 20")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Username is required")]
        [MinLength(8, ErrorMessage = "Too short Username"), MaxLength(20, ErrorMessage = "UserName must be less than 20")]
        public string UserName { get; set; } = null!;

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = null!;

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is required")]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Confirm Password is required")]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Password doesn't match.")]

        [NotMapped]
        public string ConfirmPassword { get; set; }

        public Guid? RoleID { get; set; }

        public Guid? DepartID { get; set; }

        public string? ForgotOTP { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public List<SelectListItem>? RoleList { get; set; }

        public List<SelectListItem>? DepartmentList { get; set; }

        public string? RoleName { get; set; }

        public string? DepartmentName { get; set; }
    }

    public class UserIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; }
            = new BaseFilterViewModel();

        public PagedResult<SignUpViewModel> Users { get; set; }
            = new PagedResult<SignUpViewModel>();
    }
}
