using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.Entity.Supplier;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Supplier;
using PaperMillsInventory.Models.ViewModels.TransactionType;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PaperMillsInventory.Service.Supplier
{
    public class SupplierService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : ISupplierService
    {
        public async Task<List<SupplierViewModel>> GetAllListAsync()
        {
            var oList = await _context.tbSupplier.AsNoTracking().AsQueryable().Where(a => a.Isdeleted == 1 && a.Isactive == 0).Distinct().OrderBy(a => a.SupplierName).ProjectTo<SupplierViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }


        public async Task<PagedResult<SupplierViewModel>> GetAllListAsync(BaseFilterViewModel filter,int PageNumber,int PageSize)
        {
            var oQuery = _context.tbSupplier.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(filter.strSearchTerms))
                oQuery = oQuery.Where(a => a!.SupplierName!.ToLower().Contains(filter.strSearchTerms.ToLower())
                                      || a!.Contactnumber!.ToLower().Contains(filter.strSearchTerms.ToLower())
                                      || a!.Email!.ToLower().Contains(filter.strSearchTerms.ToLower()));

            if (filter.CreatedDate.HasValue)
            {
                DateTime startDate = filter.CreatedDate.Value.AddHours(0).AddMinutes(0).AddSeconds(0);
                DateTime endDate = filter.CreatedDate.Value.AddHours(23).AddMinutes(59).AddSeconds(59);

                oQuery = oQuery.Where(x => x.CreatedDate >= startDate && x.CreatedDate <= endDate);
            }

            oQuery = oQuery.Where(x => x.Isactive == (filter.IsActive == true ? 0 : 1));

            oQuery = oQuery.Where(x => x.Isdeleted == 1);

            oQuery = filter.SortColumn switch
            {
                "Name" => filter.SortDirection == "asc" ? oQuery.OrderBy(a => a.SupplierName) : oQuery.OrderByDescending(a => a.SupplierName),
                "ContactNo" => filter.SortDirection == "asc" ? oQuery.OrderBy(a => a.Contactnumber) : oQuery.OrderByDescending(a => a.Contactnumber),
                "Email" => filter.SortDirection == "asc" ? oQuery.OrderBy(a => a.Email) : oQuery.OrderByDescending(a => a.Email),
                "CreatedDate" => filter.SortDirection == "asc" ? oQuery.OrderBy(a => a.CreatedDate) : oQuery.OrderByDescending(a => a.CreatedDate),
                _ => filter.SortDirection == "asc" ? oQuery.OrderBy(a => a.UpdatedDate) : oQuery.OrderByDescending(a => a.UpdatedDate)
            };

            var totalRecords = await oQuery.CountAsync();

            var transactions = await oQuery
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ProjectTo<SupplierViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();


            return new PagedResult<SupplierViewModel>
            {
                PageNumber = PageNumber,
                PageSize = PageSize,
                TotalRecords = totalRecords,
                Items = transactions
            };

        }

        public async Task<bool> GetExistingRecords(int? id, string name, string contactNo)
        {
            //create
            var oSupplierList = await _context.tbSupplier.AsNoTracking().Where(a => a!.SupplierName!.ToLower().Equals(name.ToLower()) && a!.Contactnumber!.ToLower().Equals(contactNo.ToLower()) && a.Isdeleted == 1 && a.Isactive == 0).ToListAsync();

            //update
            if (id != null)
            {
                oSupplierList = oSupplierList.Where(a => a.Id != id).ToList();
            }

            return oSupplierList.Count > 0;
        }

        public async Task<bool> CreateSupplier(SupplierViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oSupplierEntity = _mapper.Map<SupplierEntity>(oModel);
                oSupplierEntity.Isdeleted = 1;
                _context.tbSupplier.Add(oSupplierEntity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<SupplierViewModel> GetUsingByIdAsync(int id)
        {
            var oSupplier = await _context.tbSupplier.Where(a => a.Id.Equals(id)).ProjectTo<SupplierViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oSupplier!;
        }

        public async Task<bool> UpdateSupplier(SupplierViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var oSupplierEntity = _mapper.Map<SupplierEntity>(oModel);
                oSupplierEntity.Isdeleted = 1;
                _context.tbSupplier.Update(oSupplierEntity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteSupplierAsync(int id, string strMode, int IsActive)
        {
            var oSupplier = await _context.tbSupplier.AsNoTracking().Where(p => p.Id.Equals(id)).SingleOrDefaultAsync();
            if (oSupplier != null)
            {
                if (strMode != "Active")
                {
                    oSupplier.Isdeleted = 0;
                }

                oSupplier.Isactive = IsActive == 0 ? 1 : 0;
                oSupplier.UpdatedBy = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
                oSupplier.UpdatedDate = DateTime.Now;
                _context.tbSupplier.Update(oSupplier);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        private SupplierViewModel BaseData(SupplierViewModel Supplier, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            Supplier.SupplierID = strMode != "update" ? Guid.NewGuid() : Supplier.SupplierID;
            Supplier.Isactive = Supplier.IsChecked ? 0 : 1;

            if (strMode == "create")
            {
                Supplier.CreatedBy = user;
                Supplier.CreatedDate = DateTime.Now;
            }

            Supplier.UpdatedDate = DateTime.Now;
            Supplier.UpdatedBy = user;

            return Supplier;
        }

    }
}
