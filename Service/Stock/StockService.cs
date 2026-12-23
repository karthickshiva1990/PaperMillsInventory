using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Product;
using PaperMillsInventory.Models.Entity.Stock;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.Stock;

namespace PaperMillsInventory.Service.Stock
{
    public class StockService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : IStockService
    {
        public async Task<bool> CreateStockAsync(StockViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oStockEntity = _mapper.Map<StockEntity>(oModel);
                _context!.tbStock!.Add(oStockEntity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                 return false;
            }
        }

        public async Task<PagedResult<StockViewModel>> GetAllAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            try
            {
                var query = _context!.tbStock!.Include(p => p.Product).AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(filter.strSearchTerms))
                {
                    query = query.Where(a => a!.Product!.Product!.ToLower().Contains(filter!.strSearchTerms!.ToLower()));
                }

                if (filter!.CreatedDate!.HasValue)
                {
                    var startDate = filter!.CreatedDate!.Value.Date.AddHours(0).AddMinutes(0).AddSeconds(0);
                    var endDate = filter!.CreatedDate!.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                    query = query.Where(a => a.createddate >= startDate && a.createddate <= endDate);
                }

                var totalRecords = await query.CountAsync();

                query = filter.SortColumn switch
                {
                    "Category" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Product!.Category!.Category) : query.OrderByDescending(a => a!.Product!.Category!.Category),
                    "UnitCode" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Product!.Unit!.UnitCode) : query.OrderByDescending(a => a!.Product!.Unit!.UnitCode),
                    "Quantity" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Quantity) : query.OrderByDescending(a => a!.Quantity),
                    _ => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Product!.Product) : query.OrderByDescending(a => a!.Product!.Product)
                };

                var oList = await query.Skip((page - 1) * pageSize).Take(pageSize).ProjectTo<StockViewModel>(_mapper.ConfigurationProvider).ToListAsync();

                return new PagedResult<StockViewModel>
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
                return new PagedResult<StockViewModel>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalRecords = 100,
                    Items = null!
                };
            }
        }

        public async Task<bool> GetExistingDataAsync(int? id, Guid? productId)
        {
            try
            {
                var oStocks = await _context!.tbStock!.Include(a=>a.Product).AsNoTracking().AsQueryable().Where(a => a!.ProductID.Equals(productId)).ToListAsync();

                if (id != null)
                {
                    oStocks = oStocks.Where(a => a.Id != id).ToList();
                }

                return oStocks.Count() > 0;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private StockViewModel BaseData(StockViewModel stocks, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            if (strMode == "create")
            {
                stocks.createdby = user;
                stocks.createddate = DateTime.Now;
            }

            stocks.updatedDate = DateTime.Now;
            stocks.updatedby = user;

            return stocks;
        }
    }
}
