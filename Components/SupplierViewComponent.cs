using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Service.Category;
using PaperMillsInventory.Service.Supplier;

namespace PaperMillsInventory.Components
{
    public class SupplierViewComponent(ISupplierService _supplierService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var supplietList = await _supplierService.GetAllListAsync();
            return View(supplietList);
        }
    }
}
