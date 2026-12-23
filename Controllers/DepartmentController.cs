using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Department;
using PaperMillsInventory.Models.ViewModels.Role;
using PaperMillsInventory.Service.Department;
using PaperMillsInventory.Service.Role;

namespace PaperMillsInventory.Controllers
{
    public class DepartmentController(IDepartmentService _departService, INotyfService _toastNotification) : Controller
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
            var olist = await _departService.GetAllAsync(filter, page, pageSize);

            var model = new DepartmentIndexViewModel
            {
                Filter = filter,
                Departments = olist
            };
            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            DepartmentViewModel oDepartment= new DepartmentViewModel();
            if (id != 0)
            {
                oDepartment = await _departService.GetUsingByIdAsync(id);
                oDepartment.IsChecked = oDepartment.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
                return View(oDepartment);
            }
            return View(oDepartment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DepartmentViewModel oModel)
        {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            if (!ModelState.IsValid)
                return View(oModel);

            var oIsExists = await _departService.GetExistingDataAsync(oModel.Id, departName: oModel.DepartmentName);

            if (!oIsExists)
            {
                var oResult = oModel.Id != null ? await _departService.UpdateDepartmentAsync(oModel) : await _departService.CreateDepartmentAsync(oModel);

                if (oResult)
                {
                    _toastNotification.Success(oModel.Id != null ? "Department updated successfully.." : "Department saved successfully..");
                    return RedirectToAction("Index", "Department");
                }

                _toastNotification.Error(oModel.Id != null ? "Department not updated successfully.." : "Department not saved successfully..");
            }
            else
            {
                _toastNotification.Warning("Department already exists..");
            }
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _departService.DeleteDepartmentAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Department deleted successfully.." : "Department active status updated successfully..";
            }

            return NoContent();
        }
    }
}
