using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Supplier;

namespace PaperMillsInventory.Service.Supplier
{
    public interface ISupplierService
    {
        Task<List<SupplierViewModel>> GetAllListAsync();

        Task<PagedResult<SupplierViewModel>> GetAllListAsync(BaseFilterViewModel filter,int PageNumber,int PageSizes);

        Task<SupplierViewModel> GetUsingByIdAsync(int id);

        Task<bool> GetExistingRecords(int? id, string name, string contactNo);

        Task<bool> CreateSupplier(SupplierViewModel oModel);

        Task<bool> UpdateSupplier(SupplierViewModel oModel);

        Task<bool> DeleteSupplierAsync(int id, string strMode, int IsActive);
    }
}
