using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Account;
using PaperMillsInventory.Models.Entity.Department;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Department;

namespace PaperMillsInventory.Service.Department
{
    public class DepartmentService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : IDepartmentService
    {
        public async Task<List<DepartmentViewModel>> GetAllListAsync()
        {
            var oList = await _context.tbDepartment.AsNoTracking().AsQueryable().Where(x => x.Isdeleted == 1 && x.Isactive == 0).Distinct().OrderBy(a => a.DepartmentName).ProjectTo<DepartmentViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<PagedResult<DepartmentViewModel>> GetAllAsync(BaseFilterViewModel filter, int PageNumber, int PageSize)
        {
            var query = _context.tbDepartment.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.strSearchTerms))
                query = query.Where(x => x!.DepartmentName!.ToLower().Contains(filter.strSearchTerms));

            if (filter.CreatedDate.HasValue)
            {
                DateTime startDate = filter.CreatedDate.Value.AddHours(0).AddMinutes(0).AddSeconds(0);
                DateTime endDate = filter.CreatedDate.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                query = query.Where(x => x.CreatedDate >= startDate && x.CreatedDate <= endDate);
            }


            query = query.Where(x => x.Isactive == (filter.IsActive == true ? 0 : 1));

            query = query.Where(x => x.Isdeleted == 1);

            query = filter.SortColumn switch
            {
                "Name" => filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.DepartmentName) : query.OrderByDescending(x => x.DepartmentName),

                "Description" => filter.SortDirection == "asc"
                   ? query.OrderBy(x => x.Description)
                   : query.OrderByDescending(x => x.Description),

                "CreatedDate" => filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.CreatedDate)
                    : query.OrderByDescending(x => x.CreatedDate),

                _ => filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.UpdatedDate)
                    : query.OrderByDescending(x => x.UpdatedDate),
            };

            var totalRecords = await query.CountAsync();

            var roles = await query
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ProjectTo<DepartmentViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();


            return new PagedResult<DepartmentViewModel>
            {
                PageNumber = PageNumber,
                PageSize = PageSize,
                TotalRecords = totalRecords,
                Items = roles
            };
        }

        public async Task<bool> GetExistingDataAsync(int? id, string departName)
        {
            var oRoleList = await _context.tbDepartment.AsNoTracking().Where(a => a!.DepartmentName!.Contains(departName) && a.Isdeleted == 1 && a.Isactive == 0).ToListAsync();

            if (id != null)
            {
                oRoleList = oRoleList.Where(a => a.Id != id).ToList();
            }

            return oRoleList.Count > 0;
        }

        public async Task<bool> CreateDepartmentAsync(DepartmentViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var odepartEntity = _mapper.Map<DepartmentEntity>(oModel);
                odepartEntity.Isdeleted = 1;
                _context.tbDepartment.Add(odepartEntity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<DepartmentViewModel> GetUsingByIdAsync(int id)
        {
            var oRole = await _context.tbDepartment.Where(a => a.Id.Equals(id)).ProjectTo<DepartmentViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oRole!;
        }

        public async Task<bool> UpdateDepartmentAsync(DepartmentViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var odepartEntity = _mapper.Map<DepartmentEntity>(oModel);
                odepartEntity.Isdeleted = 1;
                _context.tbDepartment.Update(odepartEntity).Property(x => x.Id).IsModified = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteDepartmentAsync(int id, string strMode, int IsActive)
        {
            var oDepartment = await _context.tbDepartment.AsNoTracking().Where(p => p.Id.Equals(id)).SingleOrDefaultAsync();
            if (oDepartment != null)
            {
                if (strMode != "Active")
                {
                    oDepartment.Isdeleted = 0;
                }

                oDepartment.Isactive = IsActive == 0 ? 1 : 0;
                oDepartment.UpdatedBy = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
                oDepartment.UpdatedDate = DateTime.Now;
                _context.tbDepartment.Update(oDepartment!);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        private DepartmentViewModel BaseData(DepartmentViewModel depart, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            depart.DepartID = strMode != "update" ? Guid.NewGuid() : depart.DepartID;
            depart.Isactive = depart.IsChecked ? 0 : 1;

            if (strMode == "create")
            {
                depart.CreatedBy = user;
                depart.CreatedDate = DateTime.Now;
            }

            depart.UpdatedDate = DateTime.Now;
            depart.UpdatedBy = user;

            return depart;
        }
    }
}
