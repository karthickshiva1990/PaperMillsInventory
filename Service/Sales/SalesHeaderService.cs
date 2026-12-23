using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Purchase;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Sales;

namespace PaperMillsInventory.Service.Sales
{
    public class SalesHeaderService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : ISalesHeaderService
    {
        public async Task<List<SalesHeaderViewModel>> GetAllListAsync()
        {
            var oList = await _context.tbHeader.AsNoTracking().AsQueryable().Where(a => a.Isdeleted == 1 && a.Isactive == 0 && a.HeaderType == "SAL").OrderBy(a => a.HeaderDate).ProjectTo<SalesHeaderViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<PagedResult<SalesHeaderViewModel>> GetAllListAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            try
            {
                var query = _context!.tbHeader!.Include(p => p.TransactionType).Include(p => p.Supplier).AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(filter.strSearchTerms))
                {
                    query = query.Where(a => a!.TransactionType!.TransactionType!.ToLower().Contains(filter!.strSearchTerms!.ToLower())
                                   || a!.Customer!.CustomerName!.ToLower().Contains(filter.strSearchTerms.ToLower())
                                   || a!.Customer!.Contactnumber!.ToLower().Contains(filter.strSearchTerms.ToLower()));
                }

                if (filter!.CreatedDate!.HasValue)
                {
                    var startDate = filter!.CreatedDate!.Value.Date.AddHours(0).AddMinutes(0).AddSeconds(0);
                    var endDate = filter!.CreatedDate!.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                    query = query.Where(a => a.HeaderDate >= startDate && a.HeaderDate <= endDate);
                }

                query = query.Where(a => a.Isactive == (filter.IsActive ? 0 : 1));

                query = query.Where(a => a.Isdeleted == 1 && a.HeaderType == "SAL");

                var totalRecords = await query.CountAsync();

                query = filter.SortColumn switch
                {
                    "SalesDate" => filter.SortDirection == "asc" ? query.OrderBy(a => a.HeaderDate) : query.OrderByDescending(a => a.HeaderDate),
                    "Name" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Supplier!.SupplierName) : query.OrderByDescending(a => a!.Supplier!.SupplierName),
                    "ContactNo" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Supplier!.Contactnumber) : query.OrderByDescending(a => a!.Supplier!.Contactnumber),
                    "PaymentType" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.TransactionType!.TransactionType) : query.OrderByDescending(a => a!.TransactionType!.TransactionType),
                    "TotalAmount" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.TotalAmount) : query.OrderByDescending(a => a!.TotalAmount),
                    _ => filter.SortDirection == "asc" ? query.OrderBy(a => a.UpdatedDate) : query.OrderByDescending(a => a.UpdatedDate)
                };

                var oList = await query.Skip((page - 1) * pageSize).Take(pageSize).ProjectTo<SalesHeaderViewModel>(_mapper.ConfigurationProvider).ToListAsync();

                return new PagedResult<SalesHeaderViewModel>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    Items = oList
                };

            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                return new PagedResult<SalesHeaderViewModel>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalRecords = 100,
                    Items = null!
                };
            }
        }

        public async Task<bool> CreateSalesHeaderAsync(SalesHeaderViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oSalesHeaderEntity = _mapper.Map<HeaderEntity>(oModel);
                oSalesHeaderEntity.Isdeleted = 1;
                _context!.tbHeader!.Add(oSalesHeaderEntity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<SalesHeaderViewModel> GetUsingByIdAsync(int id)
        {
            var oPurchaseHeader = await _context!.tbHeader!.Include(p => p.TransactionType).Include(p => p.Customer).Include(p => p.Details).AsNoTracking().AsQueryable().Where(a => a!.Id!.Equals(id) && a.HeaderType == "SAL").ProjectTo<SalesHeaderViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();

            return oPurchaseHeader!;
        }

        public async Task<bool> UpdateSalesHeaderAsync(SalesHeaderViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var oSalesHeaderEntity = _mapper.Map<HeaderEntity>(oModel);
                oSalesHeaderEntity.Isdeleted = 1;
                _context!.tbHeader!.Update(oSalesHeaderEntity).Property(x => x.Id).IsModified = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> DeleteSalesHeaderAsync(int id, string strMode, int IsActive)
        {
            var oSales = await _context!.tbHeader!.AsNoTracking().Include(p => p.TransactionType).Include(p => p.Supplier).AsQueryable().Where(p => p!.Id!.Equals(id) && p.HeaderType=="SAL").ProjectTo<SalesHeaderViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            if (oSales != null)
            {
                oSales = BaseData(oSales, "update");
                var oSalesHeaderEntity = _mapper.Map<HeaderEntity>(oSales);
                oSalesHeaderEntity.Isdeleted = strMode != "Active" ? 0 : 1;
                oSalesHeaderEntity.Isactive = (strMode == "Active" && IsActive == 0) ? 1 : 0;
                _context!.tbHeader!.Update(oSalesHeaderEntity).Property(x => x.Id).IsModified = false; ;
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        private SalesHeaderViewModel BaseData(SalesHeaderViewModel oModel, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            oModel.Isactive = oModel.IsChecked ? 0 : 1;
            if (strMode == "create")
            {
                oModel.CreatedBy = user;
                oModel.CreatedDate = DateTime.Now;
            }

            oModel.UpdatedDate = DateTime.Now;
            oModel.UpdatedBy = user;

            return oModel;
        }
    }
}
