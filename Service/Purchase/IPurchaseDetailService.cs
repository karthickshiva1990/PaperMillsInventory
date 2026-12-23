using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Purchase;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Purchase;

namespace PaperMillsInventory.Service.Purchase
{
    public interface IPurchaseDetailService
    {
        Task<List<PurchaseDetailViewModel>> GetAllListAsync(Guid? ProductId);

        Task<List<DetailEntity?>> GetOldDetailsAsync(Guid purchaseId);
        Task<bool?> UpdatePurchase(List<DetailEntity> oldDetails, List<PurchaseDetailViewModel> newDetails);
        Task<bool> DeletePurchaseDetailAsync(List<Guid?> detailIds);
    }
}
