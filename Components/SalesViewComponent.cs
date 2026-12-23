using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Service.Customer;
using PaperMillsInventory.Service.Sales;

namespace PaperMillsInventory.Components
{
    public class SalesViewComponent(ISalesHeaderService _salesHeaderService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var salesList = await _salesHeaderService.GetAllListAsync();
            return View(salesList);
        }
    }
}
