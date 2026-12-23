using PaperMillsInventory.Models.Entity.Purchase;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Sales;

namespace PaperMillsInventory.Service.Sales
{
    public interface ISalesDetailService
    {
        Task<List<DetailEntity?>> GetOldDetailsAsync(Guid SalesId);
        Task<bool?> UpdateSales(List<DetailEntity> oldDetails, List<SalesDetailViewModel> newDetails);
        Task<bool> DeleteSalesDetailAsync(List<Guid?> detailIds);
    }
}
