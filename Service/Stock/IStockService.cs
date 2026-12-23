using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.Stock;

namespace PaperMillsInventory.Service.Stock
{
    public interface IStockService
    {
        Task<PagedResult<StockViewModel>> GetAllAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<bool> GetExistingDataAsync(int? id, Guid? productId);

        Task<bool> CreateStockAsync(StockViewModel product);

    }
}
