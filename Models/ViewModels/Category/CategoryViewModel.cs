using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.ViewModels.Category
{
    public class CategoryViewModel : BaseViewModel
    {
        public Guid? CategoryID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [DisplayName("Name")]
        [StringLength(100, ErrorMessage = "Name must be between {2} and {1} characters long.", MinimumLength = 4)]
        public string? Category { get; set; }

        [DisplayName("Description")]
        [StringLength(255, ErrorMessage = "Description must be between {2} and {1} characters long.", MinimumLength = 4)]
        public string? Description { get; set; }
    }

    public class CategoryIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; }
            = new BaseFilterViewModel();

        public PagedResult<CategoryViewModel> Categories { get; set; }
            = new PagedResult<CategoryViewModel>();
    }
}
