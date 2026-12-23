using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Customer;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Stock;
using PaperMillsInventory.Service.Category;
using PaperMillsInventory.Service.Product;
using PaperMillsInventory.Service.Purchase;
using PaperMillsInventory.Service.Stock;
using PaperMillsInventory.Service.Supplier;
using PaperMillsInventory.Service.TransactionType;
using PaperMillsInventory.Service.Units;

namespace PaperMillsInventory.Controllers
{
    public class PurchaseController(ITransactionTypeService _transService, ISupplierService _supplierService, IProductService _productService, IPurchaseHeaderService _purchaseHeaderService, IPurchaseDetailService _purchaseDetailService, IStockService _stockService,  IUnitService _unitService,INotyfService _toastNotification) : Controller
    {
        public async Task<IActionResult> Index(BaseFilterViewModel filter, int page = 1, int pageSize = 10)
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

            var olist = await _purchaseHeaderService.GetAllListAsync(filter, page, pageSize);

            var model = new PurchaseIndexViewModel
            {
                Filter = filter,
                PurchaseList = olist
            };

            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            PurchaseHeaderViewModel oModel = new PurchaseHeaderViewModel();

            if (id != null && id > 0)
            {
                oModel = await _purchaseHeaderService.GetUsingByIdAsync(id);
                oModel.IsChecked = oModel!.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
            }
            PopulateCombo(oModel);
            return View(oModel);
        }


        [HttpPost]
        public async Task<IActionResult> Create(PurchaseHeaderViewModel oModel)
        {
            ViewBag.btnName = (oModel.Id != null && oModel.Id != 0) ? "Update" : "Create";
            oModel.TotalAmount = (decimal)oModel.Details.Where(a => !a.IsDeleted).Sum(a => a.Amount);

            if (ModelState.IsValid)
            {
                var oDetailCount = oModel.Details.Where(a => a.IsDeleted == false).Count();

                if (oDetailCount > 0)
                {
                    var deleteIds = oModel.Details.Where(x => x.IsDeleted && x.DetailID != null)
                                    .Select(x => x.DetailID).ToList();

                    oModel.Details.RemoveAll(x => x.IsDeleted);

                    oModel.HeaderID = oModel.Id != null ? oModel.HeaderID : Guid.NewGuid();
                    oModel.HeaderType = "PUR";
                    oModel.Details
                    .Where(a => (a.DetailID == Guid.Empty || a.DetailID == null))
                    .ToList()
                    .ForEach(a => { a.DetailID = Guid.NewGuid(); a.HeaderID = oModel.HeaderID; });


                    var oldDetails = _purchaseDetailService.GetOldDetailsAsync(oModel.HeaderID).Result;

                    var oResult = oModel.Id != null ? await _purchaseHeaderService.UpdatePurchaseHeaderAsync(oModel) : await _purchaseHeaderService.CreatePurchaseHeaderAsync(oModel);

                    if (oResult)
                    {
                        if (deleteIds.Any())
                        {
                            await _purchaseDetailService.DeletePurchaseDetailAsync(deleteIds);
                        }

                        foreach (var item in oModel.Details)
                        {
                            var isExists = await _stockService.GetExistingDataAsync(null,productId: item.ProductID);
                            if (!isExists)
                            {
                                StockViewModel oStock = new StockViewModel();
                                oStock.ProductID = item.ProductID;
                               // oStock.Quantity = item.Quantity;
                                await _stockService.CreateStockAsync(oStock);
                            }
                        }

                        await _purchaseDetailService.UpdatePurchase(oldDetails!,oModel.Details);

                        _toastNotification.Success(oModel.Id != null ? "Purchase updated successfully.." : "Purchase saved successfully..");
                        return RedirectToAction("Index", "Purchase");
                    }
                    else
                    {
                        _toastNotification.Error(oModel.Id != null ? "Purchase not updated successfully.." : "Purchase not saved successfully..");
                    }
                }
                else
                {
                    _toastNotification.Error("Please add any one purchase detail...");
                }
            }

            PopulateCombo(oModel);
            return View(oModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetProductDetails(Guid productId)
        {
            var product = _productService.GetAllListAsync().Result.Where(x => x.ProductID == productId).Select(x => new
            {
                units = x.UnitName
            }).SingleOrDefault();

            if (product == null)
                return NotFound();

            return Json(product);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _purchaseHeaderService.DeletePurchaseHeaderAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Purchase deleted successfully.." : "Purchase active status updated successfully..";
            }

            return NoContent();
        }

        private void PopulateCombo(PurchaseHeaderViewModel oPurchaseHeader)
        {
            oPurchaseHeader.TransactionTypeList = _transService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.TransactionType, Value = a.TransactionID.ToString() }).ToList();
            oPurchaseHeader.SupplierList = _supplierService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.SupplierName, Value = a.SupplierID.ToString() }).ToList();
            oPurchaseHeader.Units = _unitService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.UnitCode, Value = a.Id.ToString() }).ToList();
            oPurchaseHeader.ProductsList = _productService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.Product, Value = a.ProductID.ToString() }).ToList();
        }
    }
}
