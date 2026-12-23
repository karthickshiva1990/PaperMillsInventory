using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Units;

namespace PaperMillsInventory.Service.Units
{
    public interface IUnitService
    {
        Task<List<UnitViewModel>> GetAllListAsync();

        Task<PagedResult<UnitViewModel>> GetAllListAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<UnitViewModel> GetByIdAsync(int id);

        Task<bool> GetByExistingRecords(int? id, string name, string unitcode, string unitType);

        Task<bool> CreateUnitAsync(UnitViewModel oModel);

        Task<bool> UpdateUnitAsync(UnitViewModel oModel);

        Task<bool> DeleteUnitAsync(int id, string strMode, int IsActive);
    }
}
