using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Units;
using PaperMillsInventory.Service.Customer;
using PaperMillsInventory.Service.Units;

namespace PaperMillsInventory.Controllers
{
    public class UnitController(IUnitService _unitService, INotyfService _toastNotification) : Controller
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
            var olist = await _unitService.GetAllListAsync(filter, page, pageSize);

            var model = new UnitIndexViewModel
            {
                Filter = filter,
                Units = olist
            };
            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            UnitViewModel oUnits = new UnitViewModel();
            if (id != 0)
            {
                oUnits = await _unitService.GetByIdAsync(id);
                oUnits.IsChecked = oUnits.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
                return View(oUnits);
            }
            return View(oUnits);
        }

        [HttpPost]
        public async Task<IActionResult> Create(UnitViewModel oModel)
        {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            if (!ModelState.IsValid)
                return View(oModel);

            var oIsExists = await _unitService.GetByExistingRecords(oModel.Id,  oModel.UnitName,oModel.UnitCode,oModel.UnitType);

            if (!oIsExists)
            {
                var oResult = oModel.Id != null ? await _unitService.UpdateUnitAsync(oModel) : await _unitService.CreateUnitAsync(oModel);

                if (oResult)
                {
                    _toastNotification.Success(oModel.Id != null ? "Unit updated successfully.." : "Unit saved successfully..");
                    return RedirectToAction("Index", "Unit");
                }

                _toastNotification.Error(oModel.Id != null ? "Unit not updated successfully.." : "Unit not saved successfully..");
            }
            else
            {
                _toastNotification.Warning("Unit already exists..");
            }
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _unitService.DeleteUnitAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Unit deleted successfully.." : "Unit active status updated successfully..";
            }

            return NoContent();
        }
    }
}
