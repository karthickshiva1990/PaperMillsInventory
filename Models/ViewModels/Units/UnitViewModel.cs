using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Customer;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.ViewModels.Units
{
    public class UnitViewModel : BaseViewModel
    {
        [DisplayName("Unit Name")]
        [Required(ErrorMessage = "Unit Name is required")]
        [StringLength(100, ErrorMessage = "Unit Name must be between {2} and {1} characters long.", MinimumLength = 1)]
        public string UnitName { get; set; } = null!;

        [DisplayName("Unit Code")]
        [Required(ErrorMessage = "Unit Code is required")]
        [StringLength(20, ErrorMessage = "Unit Code must be between {2} and {1} characters long.", MinimumLength = 1)]
        public string UnitCode { get; set; } = null!;

        [DisplayName("Unit Type")]
        [Required(ErrorMessage = "Unit Type is required")]
        [StringLength(30, ErrorMessage = "Unit Type must be between {2} and {1} characters long.", MinimumLength = 1)]
        public string UnitType { get; set; } = null!;
    }

    public class UnitIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<UnitViewModel> Units { get; set; } = new PagedResult<UnitViewModel>();
    }
}
