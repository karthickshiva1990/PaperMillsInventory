using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Account;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Role;

namespace PaperMillsInventory.Service.Role
{
    public class RoleService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : IRoleService
    {
        public async Task<List<RoleViewModel>> GetAllListAsync()
        {
            var oList = await _context.tbRole.AsNoTracking().AsQueryable().Where(x => x.Isdeleted == 1 && x.Isactive == 0).Distinct().OrderBy(a => a.Role).ProjectTo<RoleViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<PagedResult<RoleViewModel>> GetAllAsync(BaseFilterViewModel filter, int PageNumber, int PageSize)
        {
            var query = _context.tbRole.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.strSearchTerms))
                query = query.Where(x => x!.Role!.ToLower().Contains(filter.strSearchTerms));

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
                    ? query.OrderBy(x => x.Role) : query.OrderByDescending(x => x.Role),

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
                .ProjectTo<RoleViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();


            return new PagedResult<RoleViewModel>
            {
                PageNumber = PageNumber,
                PageSize = PageSize,
                TotalRecords = totalRecords,
                Items = roles
            };
        }

        public async Task<bool> GetExistingDataAsync(int? id, string roleName)
        {
            var oRoleList = await _context.tbRole.AsNoTracking().Where(a => a!.Role!.Contains(roleName) && a.Isdeleted == 1 && a.Isactive == 0).ToListAsync();

            if (id != null)
            {
                oRoleList = oRoleList.Where(a => a.Id != id).ToList();
            }

            return oRoleList.Count > 0;
        }

        public async Task<bool> CreateRoleAsync(RoleViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oRoleEntity = _mapper.Map<RoleEntity>(oModel);
                oRoleEntity.Isdeleted = 1;
                _context.tbRole.Add(oRoleEntity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<RoleViewModel> GetUsingByIdAsync(int id)
        {
            var oRole = await _context.tbRole.Where(a => a.Id.Equals(id)).ProjectTo<RoleViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oRole!;
        }

        public async Task<bool> UpdateRoleAsync(RoleViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var oRoleEntity = _mapper.Map<RoleEntity>(oModel);
                oRoleEntity.Isdeleted = 1;
                _context.tbRole.Update(oRoleEntity).Property(x => x.Id).IsModified = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteRoleAsync(int id, string strMode, int IsActive)
        {
            var oRole = await _context.tbRole.AsNoTracking().Where(p => p.Id.Equals(id)).SingleOrDefaultAsync();
            if (oRole != null)
            {
                if (strMode != "Active")
                {
                    oRole.Isdeleted = 0;
                }

                oRole.Isactive = IsActive == 0 ? 1 : 0;
                oRole.UpdatedBy = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
                oRole.UpdatedDate = DateTime.Now;
                _context.tbRole.Update(oRole!);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        private RoleViewModel BaseData(RoleViewModel role, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            role.RoleID = strMode != "update" ? Guid.NewGuid() : role.RoleID;
            role.Isactive = role.IsChecked ? 0 : 1;

            if (strMode == "create")
            {
                role.CreatedBy = user;
                role.CreatedDate = DateTime.Now;
            }

            role.UpdatedDate = DateTime.Now;
            role.UpdatedBy = user;

            return role;
        }
    }
}
