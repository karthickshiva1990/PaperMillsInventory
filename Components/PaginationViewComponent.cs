using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;

namespace PaperMillsInventory.Components
{
    public class PaginationViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(PagedResultBase model, BaseFilterViewModel filter)
        {
            ViewBag.Filter = filter;
            return View(model);
        }
    }
}
