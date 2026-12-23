using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;

namespace PaperMillsInventory.Service.Category
{
    public interface ICategoryService
    {
        Task<List<CategoryViewModel>> GetAllListAsync();

        Task<PagedResult<CategoryViewModel>> GetDataAllListAsync(BaseFilterViewModel filter, int PageNumber, int PageSize);
       
        Task<CategoryViewModel> GetUsingByIdAsync(int id);

        Task<bool> GetExistingRecords(int? id, string categoryName = "");

        Task<bool> CreateCategory(CategoryViewModel oModel);

        Task<bool> UpdateCategory(CategoryViewModel oModel);

        Task<bool> DeleteCategoryAsync(int id, string strMode, int IsActive);
    }
}
