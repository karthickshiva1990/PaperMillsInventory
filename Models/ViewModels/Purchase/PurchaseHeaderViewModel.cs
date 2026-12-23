using Microsoft.AspNetCore.Mvc.Rendering;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Purchase;
using PaperMillsInventory.Models.Entity.Supplier;
using PaperMillsInventory.Models.Entity.TransactionType;
using PaperMillsInventory.Models.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.ViewModels.Purchase
{
    public class PurchaseHeaderViewModel : BaseViewModel
    {
        public Guid HeaderID { get; set; }

        [Required(ErrorMessage = " Supplier is required")]
        public Guid SupplierID { get; set; }

        public DateTime HeaderDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Transaction is required")]
        public Guid TransactionID { get; set; }

        public string? HeaderType { get; set; }

     
        public string? SupplierName { get; set; }

        public string? ContactNo { get; set; }

        public string? TransactionName { get; set; }

        public List<SelectListItem>? TransactionTypeList { get; set; }

        public List<SelectListItem>? SupplierList { get; set; }

        public List<SelectListItem>? ProductsList { get; set; }

        public List<SelectListItem>? Units { get; set; }

        public List<PurchaseDetailViewModel> Details { get; set; } = new();

        public decimal TotalAmount { get; set; }
    }

    public class PurchaseDetailViewModel
    {
        public int? Id { get; set; }

        public Guid? DetailID { get; set; }

        public Guid HeaderID { get; set; }

        [Required(ErrorMessage = "Product is required")]
        public Guid ProductID { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Unit is required")]
        public int Unit { get; set; }

        public decimal Price { get; set; }

        public decimal? Amount { get; set; }

        public decimal? Cost { get; set; }

        public string? ProductName { get; set; }

        public bool IsDeleted { get; set; }   // 👈 Important
    }

    public class PurchaseIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<PurchaseHeaderViewModel> PurchaseList { get; set; } = new PagedResult<PurchaseHeaderViewModel>();
    }
}
