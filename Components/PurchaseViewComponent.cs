using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Service.Purchase;

namespace PaperMillsInventory.Components
{
    public class PurchaseViewComponent(IPurchaseHeaderService _purchaseHeaderService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var purchaseList = await _purchaseHeaderService.GetAllListAsync();
            return View(purchaseList);
        }
    }
}
