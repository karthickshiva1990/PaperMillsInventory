using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Product;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.ViewModels.Stock
{
    public class StockViewModel 
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? Id { get; set; }

        public Guid ProductID { get; set; }

        public string? ProductName { get; set; }

        public string? Category { get; set; }

        public string? Unit { get; set; }

        public decimal Quantity { get; set; }

        public int IsActive { get; set; }

        public ProductViewModel? Product { get; set; }

        public string? createdby { get; set; }

        public DateTime? createddate { get; set; }

        public string? updatedby { get; set; }

        public DateTime? updatedDate { get; set; }

    }

    public class StockIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<StockViewModel> Stocks { get; set; } = new PagedResult<StockViewModel>();
    }
}
