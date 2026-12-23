using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Sales;
using PaperMillsInventory.Service.Customer;
using PaperMillsInventory.Service.Product;
using PaperMillsInventory.Service.Sales;
using PaperMillsInventory.Service.TransactionType;

namespace PaperMillsInventory.Controllers
{
    public class SalesController(ITransactionTypeService _transService, ICustomerService _customerService, IProductService _productService, ISalesHeaderService _salesHeaderService, ISalesDetailService _salesDetailService, INotyfService _toastNotification) : Controller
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

            var olist = await _salesHeaderService.GetAllListAsync(filter, page, pageSize);

            var model = new SalesIndexViewModel
            {
                Filter = filter,
                SalesList = olist
            };

            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            SalesHeaderViewModel oModel = new SalesHeaderViewModel();

            if (id != null && id > 0)
            {
                oModel = await _salesHeaderService.GetUsingByIdAsync(id);
                oModel.IsChecked = oModel!.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
            }
            PopulateCombo(oModel);
            return View(oModel);
        }


        [HttpPost]
        public async Task<IActionResult> Create(SalesHeaderViewModel oModel)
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
                    oModel.HeaderType = "SAL";
                    oModel.Details.Where(a => (a.DetailID == Guid.Empty || a.DetailID == null)).ToList()
                          .ForEach(a => { a.DetailID = Guid.NewGuid(); a.HeaderID = oModel.HeaderID; });

                    var oldDetails = _salesDetailService.GetOldDetailsAsync(oModel.HeaderID).Result;

                    var oResult = oModel.Id != null ? await _salesHeaderService.UpdateSalesHeaderAsync(oModel) : await _salesHeaderService.CreateSalesHeaderAsync(oModel);

                    if (oResult)
                    {
                        if (deleteIds.Any())
                        {
                            await _salesDetailService.DeleteSalesDetailAsync(deleteIds);
                        }

                        await _salesDetailService.UpdateSales(oldDetails!, oModel.Details);

                        _toastNotification.Success(oModel.Id != null ? "Sales updated successfully.." : "Sales saved successfully..");
                        return RedirectToAction("Index", "Sales");
                    }
                    else
                    {
                        _toastNotification.Error(oModel.Id != null ? "Sales not updated successfully.." : "Sales not saved successfully..");
                    }
                }
                else
                {
                    _toastNotification.Error("Please add any one sales detail...");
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
                availableqty = x.Quantity,
                units = x.UnitName + "E_BR"+ x.UnitId + "E_BR" + x.SalesPrice + "E_BR" + x.CostPrice
            }).SingleOrDefault();

            if (product == null)
                return NotFound();

            return Json(product);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _salesHeaderService.DeleteSalesHeaderAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "Sales deleted successfully.." : "Sales active status updated successfully..";
            }

            return NoContent();
        }

        private void PopulateCombo(SalesHeaderViewModel oSalesHeader)
        {
            oSalesHeader.TransactionTypeList = _transService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.TransactionType, Value = a.TransactionID.ToString() }).ToList();
            oSalesHeader.CustomerList = _customerService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.CustomerName, Value = a.CustomerID.ToString() }).ToList();
            oSalesHeader.ProductsList = _productService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.Product, Value = a.ProductID.ToString() }).ToList();
        }
    }
}
