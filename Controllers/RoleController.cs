using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Role;
using PaperMillsInventory.Service.Account;
using PaperMillsInventory.Service.Role;

namespace PaperMillsInventory.Controllers
{
    public class RoleController(IRoleService _roleService, INotyfService _toastNotification) : Controller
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
            var olist = await _roleService.GetAllAsync(filter, page, pageSize);

            var model = new RoleIndexViewModel
            {
                Filter = filter,
                Roles = olist
            };
            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            RoleViewModel oRole = new RoleViewModel();
            if (id != 0)
            {
                oRole = await _roleService.GetUsingByIdAsync(id);
                oRole.IsChecked = oRole.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
                return View(oRole);
            }
            return View(oRole);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleViewModel oModel)
        {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            if (!ModelState.IsValid)
                return View(oModel);

            var oIsExists = await _roleService.GetExistingDataAsync(oModel.Id, roleName: oModel.Role);

            if (!oIsExists)
            {
                var oResult = oModel.Id != null ? await _roleService.UpdateRoleAsync(oModel) : await _roleService.CreateRoleAsync(oModel);

                if (oResult)
                {
                    _toastNotification.Success(oModel.Id != null ? "Role updated successfully.." : "Role saved successfully..");
                    return RedirectToAction("Index", "Role");
                }

                _toastNotification.Error(oModel.Id != null ? "Role not updated successfully.." : "Role not saved successfully..");
            }
            else
            {
                _toastNotification.Warning("Role already exists..");
            }
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _roleService.DeleteRoleAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Role deleted successfully.." : "Role active status updated successfully..";
            }

            return NoContent();
        }
    }
}
