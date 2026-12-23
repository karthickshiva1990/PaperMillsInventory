using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Customer;
using PaperMillsInventory.Service.Customer;

namespace PaperMillsInventory.Controllers
{
    public class CustomerController(ICustomerService _customerService, INotyfService _toastNotification) : Controller
    {
        public async Task<IActionResult> Index(BaseFilterViewModel filter,int page=1,int pageSize=10)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(TempData["statusmessage"])))
            {
                _toastNotification.Success(Convert.ToString(TempData["statusMessage"]));
            }

            if (!Request.Query.Any())
            {
                filter.IsActive = true;
            }

            filter.IsExpanded = filter.HasAnyFilter();

            var olist = await _customerService.GetAllListAsync(filter,page, pageSize);

            var model = new CustomerIndexViewModel
            {
                Filter = filter,
                Customers = olist
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            CustomerViewModel oCustomer = new CustomerViewModel();
            if (id != 0)
            {
                oCustomer = await _customerService.GetByIdAsync(id);
                oCustomer.IsChecked = oCustomer.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
                return View(oCustomer);
            }
            return View(oCustomer);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerViewModel oModel)
        {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            if (!ModelState.IsValid)
            {
                return View(oModel);
            }

            var oIsExists = await _customerService.GetByExistingRecords(oModel.Id, name: oModel!.CustomerName!, contactNo: oModel!.Contactnumber!);

            if (oIsExists)
            {
                _toastNotification.Warning("Customer Name already exists..");
                return View(oModel);
            }

            var oResult = oModel.Id != null ? await _customerService.UpdateCustomerAsync(oModel) : await _customerService.CreateCustomerAsync(oModel);

            if (oResult)
            {
                _toastNotification.Success(oModel.Id != null ? "Customer updated successfully.." : "Customer saved successfully..");
                return RedirectToAction("Index", "Customer");
            }

            _toastNotification.Error(oModel.Id != null ? "Customer not updated successfully.." : "Customer not saved successfully..");
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _customerService.DeleteCustomerAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Customer deleted successfully.." : "Customer active status updated successfully..";
            }

            return NoContent();
        }
    }
}
