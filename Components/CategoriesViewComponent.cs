using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Service.Category;

namespace PaperMillsInventory.Components
{
    public class CategoriesViewComponent(ICategoryService _categoryService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categoryList = await _categoryService.GetAllListAsync();
            return View(categoryList);
        }
    }
}
