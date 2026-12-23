using Microsoft.AspNetCore.Mvc.Rendering;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Purchase;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.ViewModels.Sales
{
    public class SalesHeaderViewModel : BaseViewModel
    {
        public Guid HeaderID { get; set; }

        [Required(ErrorMessage = " Customer is required")]
        public Guid CustomerID { get; set; }

        public DateTime HeaderDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Transaction is required")]
        public Guid TransactionID { get; set; }

        public string? HeaderType { get; set; }

        public string? CustomerName { get; set; }

        public string? ContactNo { get; set; }

        public string? TransactionName { get; set; }

        public List<SelectListItem>? TransactionTypeList { get; set; }

        public List<SelectListItem>? CustomerList { get; set; }

        public List<SelectListItem>? ProductsList { get; set; }

        public List<SalesDetailViewModel> Details { get; set; } = new();

        public decimal TotalAmount { get; set; }
    }

    public class SalesDetailViewModel
    {
        public int? Id { get; set; }

        public Guid? DetailID { get; set; }

        public Guid HeaderID { get; set; }

        [Required(ErrorMessage = "Product is required")]
        public Guid ProductID { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        public decimal Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal? Amount { get; set; }

        public decimal? Cost { get; set; }

        public int Unit { get; set; }

        public string? ProductName { get; set; }

        [NotMapped]
        public string? UnitCode { get; set; }

        [NotMapped]
        public decimal? AvilableQty { get; set; }

        public bool IsDeleted { get; set; }   // 👈 Important
    }

    public class SalesIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<SalesHeaderViewModel> SalesList { get; set; } = new PagedResult<SalesHeaderViewModel>();
    }
}
