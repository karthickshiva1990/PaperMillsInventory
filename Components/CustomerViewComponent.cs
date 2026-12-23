using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Service.Customer;
using PaperMillsInventory.Service.Supplier;

namespace PaperMillsInventory.Components
{
    public class CustomerViewComponent(ICustomerService _customerService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var customerList = await _customerService.GetAllListAsync();
            return View(customerList);
        }
    }
}
