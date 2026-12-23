using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Service.Category;
using System.Threading.Tasks;

namespace PaperMillsInventory.Controllers
{
    public class CategoryController(ICategoryService _categoryService, INotyfService _toastNotification) : Controller
    {
        public async Task<IActionResult> Index(BaseFilterViewModel filter, int page = 1, int pageSize = 10)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(TempData["statusMessage"])))
            {
                _toastNotification.Success(Convert.ToString(TempData["statusMessage"]));
            }

            if (!Request.Query.Any())
            {
                filter.IsActive = true;
            }

            filter.IsExpanded = filter.HasAnyFilter();// panded after search
            var olist = await _categoryService.GetDataAllListAsync(filter, page, pageSize);

            var model = new CategoryIndexViewModel
            {
                Filter = filter,
                Categories = olist
            };
            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            CategoryViewModel oCategory = new CategoryViewModel();
            if (id != 0)
            {
                oCategory = await _categoryService.GetUsingByIdAsync(id);
                oCategory.IsChecked = oCategory.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
                return View(oCategory);
            }
            return View(oCategory);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryViewModel oModel)
        {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            if (!ModelState.IsValid)
                return View(oModel);

            var oIsExists = await _categoryService.GetExistingRecords(oModel.Id, categoryName: oModel!.Category!);

            if (!oIsExists)
            {
                var oResult = oModel.Id != null ? await _categoryService.UpdateCategory(oModel) : await _categoryService.CreateCategory(oModel);

                if (oResult)
                {
                    _toastNotification.Success(oModel.Id != null ? "Category updated successfully.." : "Category saved successfully..");
                    return RedirectToAction("Index", "Category");
                }

                _toastNotification.Error(oModel.Id != null ? "Category not updated successfully.." : "Category not saved successfully..");
            }
            else
            {
                _toastNotification.Warning("Category Name already exists..");
            }
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _categoryService.DeleteCategoryAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Category deleted successfully.." : "Category active status updated successfully..";
            }

            return NoContent();
        }
    }
}
