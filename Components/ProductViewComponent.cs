using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Service.Customer;
using PaperMillsInventory.Service.Product;

namespace PaperMillsInventory.Components
{
    public class ProductViewComponent(IProductService _productService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var productList = await _productService.GetAllListAsync();
            return View(productList);
        }
    }
}
