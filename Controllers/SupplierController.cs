using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Supplier;
using PaperMillsInventory.Service.Category;
using PaperMillsInventory.Service.Supplier;

namespace PaperMillsInventory.Controllers
{
    public class SupplierController(ISupplierService _supplierService, INotyfService _toastNotification) : Controller
    {
        public async Task<IActionResult> Index(BaseFilterViewModel filter,int page = 1,int pageSize = 10)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(TempData["statusMessage"])))
            {
                _toastNotification.Success(Convert.ToString(TempData["statusMessage"]));
            }

            if (!Request.Query.Any())
            {
                filter.IsActive = true;
                // collapsed
            }

            filter.IsExpanded = filter.HasAnyFilter();// panded after search

            var olist = await _supplierService.GetAllListAsync(filter, page, pageSize);

            var model = new SupplierIndexModel
            {
                Filter = filter,
                Suppliers = olist
            };
            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            SupplierViewModel oSupplier = new SupplierViewModel();
            if (id != 0)
            {
                oSupplier = await _supplierService.GetUsingByIdAsync(id);
                oSupplier.IsChecked = oSupplier.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
                return View(oSupplier);
            }
            return View(oSupplier);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupplierViewModel oModel)
        {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            if (!ModelState.IsValid)
            {
                return View(oModel);
            }

            var oIsExists = await _supplierService.GetExistingRecords(oModel.Id, name: oModel!.SupplierName!,contactNo: oModel!.Contactnumber!);

            if (oIsExists)
            {
                _toastNotification.Warning("Supplier Name already exists..");
                return View(oModel);
            }

            var oResult = oModel.Id != null ? await _supplierService.UpdateSupplier(oModel) : await _supplierService.CreateSupplier(oModel);

            if (oResult)
            {
                _toastNotification.Success(oModel.Id != null ? "Supplier updated successfully.." : "Supplier saved successfully..");
                return RedirectToAction("Index", "Supplier");
            }

            _toastNotification.Error(oModel.Id != null ? "Supplier not updated successfully.." : "Supplier not saved successfully..");
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _supplierService.DeleteSupplierAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Supplier deleted successfully.." : "Supplier active status updated successfully..";
            }

            return NoContent();
        }
    }
}
