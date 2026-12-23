using Microsoft.AspNetCore.Mvc.Rendering;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.Entity.Supplier;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Supplier;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.ViewModels.Product
{
    public class ProductViewModel : BaseViewModel
    {

        // ✅ MAIN IDENTIFIER
        public Guid ProductID { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        [DisplayName("Product Name")]
        [StringLength(100, ErrorMessage = "Product Name must be between {2} and {1} characters long.", MinimumLength = 4)]
        public string Product { get; set; } = null!;

        [Required(ErrorMessage = "Category is required")]
        public Guid CategoryID { get; set; }

        [DisplayName("Quantity")]
        public decimal Quantity { get; set; }

        [DisplayName("Units")]
        [Required(ErrorMessage = "Units is required")]
        public int UnitId { get; set; }

        // Display names
        public string? CategoryName { get; set; }

        [Required(ErrorMessage = "Purchase Price is required")]
        [DisplayName("Purchase Price")]
        public double CostPrice { get; set; }

        [Required(ErrorMessage = "Sales Price is required")]
        [DisplayName("Sales Price")]
        public double SalesPrice { get; set; }

        public string? UnitName { get; set; }

        // Dropdowns
        public List<SelectListItem>? Categories { get; set; }

        public List<SelectListItem>? Units { get; set; }
    }

    public class ProductQty
    {
        public Guid ProductID { get; set; }
        public int? Quantity { get; set; }
    }

    public class ProductIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<ProductViewModel> Products { get; set; } = new PagedResult<ProductViewModel>();
    }
}
