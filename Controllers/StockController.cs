using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Stock;
using PaperMillsInventory.Service.Category;
using PaperMillsInventory.Service.Stock;

namespace PaperMillsInventory.Controllers
{
    public class StockController(IStockService _stockService) : Controller
    {
        public async Task<IActionResult> Index(BaseFilterViewModel filter, int page = 1, int pageSize = 10)
        {
            if (!Request.Query.Any())
            {
                filter.IsActive = true;
            }

            filter.IsExpanded = filter.HasAnyFilter();// panded after search
            var olist = await _stockService.GetAllAsync(filter, page, pageSize);

            var model = new StockIndexViewModel
            {
                Filter = filter,
                Stocks = olist
            };
            return View(model);
        }
    }
}
