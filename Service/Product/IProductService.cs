using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.TransactionType;

namespace PaperMillsInventory.Service.Product
{
    public interface IProductService
    {
        Task<List<ProductViewModel>> GetAllListAsync();
        Task<PagedResult<ProductViewModel>> GetAllAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<bool> GetExistingDataAsync(int? id, string productName, string category);

        Task<bool> CreateProductAsync(ProductViewModel product);

        Task<ProductViewModel> GetUsingByIdAsync(int id);

        Task<bool> UpdateProduct(ProductViewModel product);


        Task<bool> DeleteProductAsync(int id, string strMode, int IsActive);

    }
}
