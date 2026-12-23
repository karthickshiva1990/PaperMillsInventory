using AutoMapper;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.Purchase;

namespace PaperMillsInventory.Service.Purchase
{
    public interface IPurchaseHeaderService
    {
        Task<List<PurchaseHeaderViewModel>> GetAllListAsync();

        Task <PagedResult<PurchaseHeaderViewModel>> GetAllListAsync(BaseFilterViewModel filter,int  page,int pageSize);

        Task<bool> CreatePurchaseHeaderAsync(PurchaseHeaderViewModel oModel);

        Task<PurchaseHeaderViewModel> GetUsingByIdAsync(int id);

        Task<bool> UpdatePurchaseHeaderAsync(PurchaseHeaderViewModel oModel);

        Task<bool> DeletePurchaseHeaderAsync(int id, string strMode, int IsActive);
    }
}
