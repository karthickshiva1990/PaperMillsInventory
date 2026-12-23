using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.Role;

namespace PaperMillsInventory.Service.Role
{
    public interface IRoleService
    {
        Task<List<RoleViewModel>> GetAllListAsync();

        Task<PagedResult<RoleViewModel>> GetAllAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<bool> GetExistingDataAsync(int? id, string roleName);

        Task<bool> CreateRoleAsync(RoleViewModel model);

        Task<RoleViewModel> GetUsingByIdAsync(int id);

        Task<bool> UpdateRoleAsync(RoleViewModel model);

        Task<bool> DeleteRoleAsync(int id, string strMode, int IsActive);
    }
}
