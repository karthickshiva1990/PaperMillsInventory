using Microsoft.AspNetCore.Mvc.Rendering;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Product;

namespace PaperMillsInventory.Models.ViewModels.Reports
{
    public class MonthlySalesReportViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Profit { get; set; }

        public decimal ProfitPercentage { get; set; }

       // public List<SelectListItem>? Years { get; set; }
    }

    public class DailySalesReportViewModel
    {
        public DateTime SalesDate { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Profit { get; set; }

        public decimal ProfitPercentage { get; set; }
    }

    public class ProductReportViewModel
    {
        public Guid ProductID { get; set; }
        public string? Product { get; set; }

        public decimal SoldQty { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Profit { get; set; }

        public decimal ProfitPercentage { get; set; }
    }

    public class ReportIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<MonthlySalesReportViewModel> MonthlyReport { get; set; } = new PagedResult<MonthlySalesReportViewModel>();

        public PagedResult<DailySalesReportViewModel> DailySalesReport { get; set; } = new PagedResult<DailySalesReportViewModel>();

        public PagedResult<ProductReportViewModel> ProductReport { get; set; } = new PagedResult<ProductReportViewModel>();
    }
}
