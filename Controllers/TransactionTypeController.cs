using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.TransactionType;
using PaperMillsInventory.Service.Category;
using PaperMillsInventory.Service.TransactionType;

namespace PaperMillsInventory.Controllers
{
    public class TransactionTypeController(ITransactionTypeService _transTypeService, INotyfService _toastNotification) : Controller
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

            var oList = await _transTypeService.GetAllListAsync(filter, page, pageSize);

            var model = new TransactionTypeIndexModel
            {
                Filter = filter,
                Transactions = oList
            };

            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            TransactionTypeViewModel otransType = new TransactionTypeViewModel();
            if (id != 0)
            {
                otransType = await _transTypeService.GetByIdAsync(id);
                otransType.IsChecked = otransType.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
                return View(otransType);
            }
            return View(otransType);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TransactionTypeViewModel oModel)
        {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            if (!ModelState.IsValid)
            {
                return View(oModel);
            }

            var oIsExists = await _transTypeService.GetExistingRecords(oModel.Id, transType: oModel!.TransactionType!);

            if (oIsExists)
            {
                _toastNotification.Warning("Transaction Type already exists..");
                return View(oModel);
            }

            var oResult = oModel.Id != null ? await _transTypeService.UpdateTransactionType(oModel) : await _transTypeService.CreateTransactionType(oModel);

            if (oResult)
            {
                _toastNotification.Success(oModel.Id != null ? "Transaction Type updated successfully.." : "Transaction Type saved successfully..");
                return RedirectToAction("Index", "TransactionType");
            }

            _toastNotification.Error(oModel.Id != null ? "Transaction Type not updated successfully.." : "Transaction Type not saved successfully..");
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _transTypeService.DeleteTransactionType(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ?  "Transaction Type deleted successfully.." : "Transaction Type updated successfully..";
            }

            return NoContent();
        }
    }
}
