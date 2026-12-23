using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Department;
using PaperMillsInventory.Models.ViewModels.Role;

namespace PaperMillsInventory.Service.Department
{
    public interface IDepartmentService
    {
        Task<List<DepartmentViewModel>> GetAllListAsync();

        Task<PagedResult<DepartmentViewModel>> GetAllAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<bool> GetExistingDataAsync(int? id, string departName);

        Task<bool> CreateDepartmentAsync(DepartmentViewModel model);

        Task<DepartmentViewModel> GetUsingByIdAsync(int id);

        Task<bool> UpdateDepartmentAsync(DepartmentViewModel model);

        Task<bool> DeleteDepartmentAsync(int id, string strMode, int IsActive);
    }
}
