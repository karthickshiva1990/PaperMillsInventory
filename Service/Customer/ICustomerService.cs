using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Customer;
using PaperMillsInventory.Models.ViewModels.Supplier;

namespace PaperMillsInventory.Service.Customer
{
    public interface ICustomerService
    {
        Task<List<CustomerViewModel>> GetAllListAsync();

        Task<PagedResult<CustomerViewModel>> GetAllListAsync(BaseFilterViewModel filter,int page, int pageSize);

        Task<CustomerViewModel> GetByIdAsync(int id);

        Task<bool> GetByExistingRecords(int? id, string name, string contactNo);

        Task<bool> CreateCustomerAsync(CustomerViewModel customer);

        Task<bool> UpdateCustomerAsync(CustomerViewModel customer);

        Task<bool> DeleteCustomerAsync(int id, string strMode, int IsActive);
    }
}
