using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.ViewModels.Supplier
{
    public class SupplierViewModel : BaseViewModel
    {
        public Guid? SupplierID { get; set; }

        [Required(ErrorMessage = "Supplier Name is required")]
        [DisplayName("Supplier Name")]
        [StringLength(100, ErrorMessage = "Supplier Name must be between {2} and {1} characters long.", MinimumLength = 5)]
        public string? SupplierName { get; set; }

        [Required(ErrorMessage = "Contact No. is required")]
        [DisplayName("Contact No.")]
        [StringLength(15, ErrorMessage = "Contact No. must be between {2} and {1} characters long.", MinimumLength = 10)]
        public string? Contactnumber { get; set; }


        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }
    }

    public class SupplierIndexModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<SupplierViewModel> Suppliers { get; set; } = new PagedResult<SupplierViewModel>();
    }
}
