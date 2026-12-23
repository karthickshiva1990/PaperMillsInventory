using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Sales;

namespace PaperMillsInventory.Service.Sales
{
    public interface ISalesHeaderService
    {
        Task<List<SalesHeaderViewModel>> GetAllListAsync();

        Task<PagedResult<SalesHeaderViewModel>> GetAllListAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<bool> CreateSalesHeaderAsync(SalesHeaderViewModel oModel);

        Task<SalesHeaderViewModel> GetUsingByIdAsync(int id);

        Task<bool> UpdateSalesHeaderAsync(SalesHeaderViewModel oModel);

        Task<bool> DeleteSalesHeaderAsync(int id, string strMode, int IsActive);
    }
}
