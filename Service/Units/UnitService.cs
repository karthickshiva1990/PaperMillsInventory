using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Customer;
using PaperMillsInventory.Models.Entity.Units;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Customer;
using PaperMillsInventory.Models.ViewModels.Units;

namespace PaperMillsInventory.Service.Units
{
    public class UnitService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : IUnitService
    {
        public async Task<List<UnitViewModel>> GetAllListAsync()
        {
            var oList = await _context.Unit.AsNoTracking().AsQueryable().Where(a => a.Isdeleted == 1 && a.Isactive == 0).Distinct().OrderBy(a => a.UnitName).ProjectTo<UnitViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<PagedResult<UnitViewModel>> GetAllListAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            var query = _context.Unit.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(filter.strSearchTerms))
                query = query.Where(a => a!.UnitName!.ToLower().Contains(filter.strSearchTerms.ToLower())
                                     || a!.UnitCode!.ToLower().Contains(filter.strSearchTerms.ToLower())
                                     || a!.UnitType!.ToLower().Contains(filter.strSearchTerms.ToLower()));

            if (filter.CreatedDate.HasValue)
            {
                var startDate = filter.CreatedDate.Value.Date.AddHours(0).AddMinutes(0).AddSeconds(0);
                var endDate = filter.CreatedDate.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                query = query.Where(a => a.CreatedDate >= startDate && a.CreatedDate <= endDate);
            }

            query = query.Where(a => a.Isactive == (filter.IsActive ? 0 : 1));

            query = query.Where(a => a.Isdeleted == 1);

            var totalRecords = await query.CountAsync();

            query = filter.SortColumn switch
            {
                "UnitName" => filter.SortDirection == "asc" ? query.OrderBy(a => a.UnitName) : query.OrderByDescending(a => a.UnitName),
                "UnitCode" => filter.SortDirection == "asc" ? query.OrderBy(a => a.UnitCode) : query.OrderByDescending(a => a.UnitCode),
                "UnitType" => filter.SortDirection == "asc" ? query.OrderBy(a => a.UnitType) : query.OrderByDescending(a => a.UnitType),
                "CreatedDate" => filter.SortDirection == "asc" ? query.OrderBy(a => a.CreatedDate) : query.OrderByDescending(a => a.CreatedDate),
                _ => filter.SortDirection == "asc" ? query.OrderBy(a => a.UpdatedDate) : query.OrderByDescending(a => a.UpdatedDate)
            };

            var oList = await query.Skip((page - 1) * pageSize).Take(pageSize).ProjectTo<UnitViewModel>(_mapper.ConfigurationProvider).ToListAsync();

            return new PagedResult<UnitViewModel>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Items = oList
            };
        }

        public async Task<bool> GetByExistingRecords(int? id, string name,string unitcode, string unitType)
        {
            var oUnits = await _context.Unit.AsNoTracking().AsQueryable().Where(a => a!.UnitName!.ToLower().Equals(name.ToLower()) && a!.UnitCode!.ToLower().Equals(unitcode) && a!.UnitType!.ToLower().Equals(unitType) && a.Isdeleted == 1 && a.Isactive == 0).ToListAsync();

            if (id != null)
            {
                oUnits = oUnits.Where(a => a.Id != id).ToList();
            }

            return oUnits.Count() > 0;
        }


        public async Task<bool> CreateUnitAsync(UnitViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oUnitsEntity = _mapper.Map<UnitsEntity>(oModel);
                oUnitsEntity.Isdeleted = 1;
                _context.Unit.Add(oUnitsEntity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<UnitViewModel> GetByIdAsync(int id)
        {
            var oUnits = await _context.Unit.AsNoTracking().AsQueryable().Where(a => a.Id.Equals(id)).ProjectTo<UnitViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oUnits!;
        }

        public async Task<bool> UpdateUnitAsync(UnitViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var oUnitsEntity = _mapper.Map<UnitsEntity>(oModel);
                oUnitsEntity.Isdeleted = 1;
                _context.Unit.Update(oUnitsEntity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteUnitAsync(int id, string strMode, int IsActive)
        {
            var oUnits = await _context.Unit.AsNoTracking().AsQueryable().Where(p => p.Id.Equals(id)).SingleOrDefaultAsync();
            if (oUnits != null)
            {
                if (strMode != "Active")
                {
                    oUnits.Isdeleted = 0;
                }

                oUnits.Isactive = IsActive == 0 ? 1 : 0;
                oUnits.UpdatedBy = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
                oUnits.UpdatedDate = DateTime.Now;
                _context.Unit.Update(oUnits);
                await _context.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        private UnitViewModel BaseData(UnitViewModel units, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            units.Isactive = units.IsChecked ? 0 : 1;

            if (strMode == "create")
            {
                units.CreatedBy = user;
                units.CreatedDate = DateTime.Now;
            }

            units.UpdatedDate = DateTime.Now;
            units.UpdatedBy = user;

            return units;
        }

    }
}
