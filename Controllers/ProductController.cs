using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Service.Category;
using PaperMillsInventory.Service.Product;
using PaperMillsInventory.Service.Supplier;
using PaperMillsInventory.Service.Units;

namespace PaperMillsInventory.Controllers
{
    public class ProductController(IProductService _productService, ICategoryService _categoryService, IUnitService _unitService, INotyfService _toastNotification) : Controller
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


            var olist = await _productService.GetAllAsync(filter, page, pageSize);

            var model = new ProductIndexViewModel
            {
                Filter = filter,
                Products = olist
            };
            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            ProductViewModel oProduct = new ProductViewModel();

            if (id != 0)
            {
                oProduct = await _productService.GetUsingByIdAsync(id);
                oProduct.IsChecked = oProduct.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
            }
            PopulateCombo(oProduct);
            return View(oProduct);
        }

      

        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel oModel)
         {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            PopulateCombo(oModel);

            if (!ModelState.IsValid)
            {
                return View(oModel);
            }

            var oIsExists = await _productService.GetExistingDataAsync(oModel.Id, productName: oModel.Product, category: null!);

            if (oIsExists)
            {
                _toastNotification.Warning("Product Name already exists..");
                return View(oModel);
            }

            var oResult = oModel.Id != null ? await _productService.UpdateProduct(oModel) : await _productService.CreateProductAsync(oModel);

            if (oResult)
            {
                _toastNotification.Success(oModel.Id != null ? "Product updated successfully.." : "Product saved successfully..");
                return RedirectToAction("Index", "Product");
            }

            _toastNotification.Error(oModel.Id != null ? "Product not updated successfully.." : "Product not saved successfully..");
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _productService.DeleteProductAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Product deleted successfully.." : "Product active status updated successfully..";
            }

            return NoContent();
        }

        private void PopulateCombo(ProductViewModel oProduct)
        {
            oProduct.Categories = _categoryService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.Category, Value = a.CategoryID.ToString() }).ToList();
            oProduct.Units = _unitService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.UnitCode, Value = a.Id.ToString() }).ToList();
        }

    }
}
