using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.Reports;
using PaperMillsInventory.Service.Reports;
using System.Threading.Tasks;

namespace PaperMillsInventory.Controllers
{
    public class ReportController(IReportsService _reportsService) : Controller
    {
        public async Task<IActionResult> MonthlyReport(BaseFilterViewModel filter, int page = 1, int pageSize = 10)
        {

            if (!Request.Query.Any())
            {
                filter.IsActive = true;
            }

            filter.IsExpanded = filter.HasAnyFilter();

            var olist = await _reportsService.GetAllMontlyListAsync(filter, page, pageSize);

            var model = new ReportIndexViewModel
            {
                Filter = filter,
                MonthlyReport = olist
            };

            return View(model);
        }

        public async Task<IActionResult> DailySalesReport(BaseFilterViewModel filter, int page = 1, int pageSize = 10)
        {

            if (!Request.Query.Any())
            {
                filter.IsActive = true;
            }

            filter.IsExpanded = filter.HasAnyFilter();

            var olist = await _reportsService.GetAllDateWiseListAsync(filter, page, pageSize);

            var model = new ReportIndexViewModel
            {
                Filter = filter,
                DailySalesReport = olist
            };

            return View(model);
        }

        public async Task<IActionResult> ProductWiseReport(BaseFilterViewModel filter, int page = 1, int pageSize = 10)
        {

            if (!Request.Query.Any())
            {
                filter.IsActive = true;
            }

            filter.IsExpanded = filter.HasAnyFilter();

            var olist = await _reportsService.GetAllProductReportListAsync(filter, page, pageSize);

            var model = new ReportIndexViewModel
            {
                Filter = filter,
                ProductReport = olist
            };

            return View(model);
        }
    }
}
