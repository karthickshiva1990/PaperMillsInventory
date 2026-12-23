using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Customer;
using PaperMillsInventory.Models.Entity.Product;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Customer;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.TransactionType;

namespace PaperMillsInventory.Service.Product
{
    public class ProductService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : IProductService
    {
        public async Task<List<ProductViewModel>> GetAllListAsync()
        {
            var oList = await _context.tbProduct.AsNoTracking().AsQueryable().Where(a => a.Isdeleted == 1 && a.Isactive == 0).OrderBy(a => a.Product).ProjectTo<ProductViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<PagedResult<ProductViewModel>> GetAllAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            try
            {
                var query = _context!.tbProduct!.Include(p => p.Category).Include(p => p.Unit).AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(filter.strSearchTerms))
                {
                    query = query.Where(a => a!.Product!.ToLower().Contains(filter!.strSearchTerms!.ToLower()));
                }

                if (filter!.CreatedDate!.HasValue)
                {
                    var startDate = filter!.CreatedDate!.Value.Date.AddHours(0).AddMinutes(0).AddSeconds(0);
                    var endDate = filter!.CreatedDate!.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                    query = query.Where(a => a.CreatedDate >= startDate && a.CreatedDate <= endDate);
                }

                query = query.Where(a => a.Isactive == (filter.IsActive ? 0 : 1));

                query = query.Where(a => a.Isdeleted == 1);

                var totalRecords = await query.CountAsync();

                query = filter.SortColumn switch
                {
                    "Product" => filter.SortDirection == "asc" ? query.OrderBy(a => a.Product) : query.OrderByDescending(a => a.Product),
                    "Category" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Category!.Category) : query.OrderByDescending(a => a!.Category!.Category),
                    "CostPrice" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.CostPrice) : query.OrderByDescending(a => a!.CostPrice),
                    "SalesPrice" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.SalesPrice) : query.OrderByDescending(a => a!.SalesPrice),
                    "Quantity" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Quantity) : query.OrderByDescending(a => a!.Quantity),
                    "CreatedDate" => filter.SortDirection == "asc" ? query.OrderBy(a => a.CreatedDate) : query.OrderByDescending(a => a.CreatedDate),
                    _ => filter.SortDirection == "asc" ? query.OrderBy(a => a.UpdatedDate) : query.OrderByDescending(a => a.UpdatedDate)
                };

                var oList = await query.Skip((page - 1) * pageSize).Take(pageSize).ProjectTo<ProductViewModel>(_mapper.ConfigurationProvider).ToListAsync();

                return new PagedResult<ProductViewModel>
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
                return new PagedResult<ProductViewModel>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalRecords = 100,
                    Items = null!
                };
            }
        }

        public async Task<bool> GetExistingDataAsync(int? id, string productName, string category)
        {
            try
            {
    //            var props = _context.Model
    //.FindEntityType(typeof(ProductEntity))
    //.GetProperties();

                var oProducts = await _context!.tbProduct!.AsNoTracking().AsQueryable().Where(a => a!.Product!.ToLower().Equals(productName.ToLower()) && a.Isdeleted == 1 && a.Isactive == 0).ToListAsync();

                if (id != null)
                {
                    oProducts = oProducts.Where(a => a.Id != id).ToList();
                }

                return oProducts.Count() > 0;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> CreateProductAsync(ProductViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oProductEntity = _mapper.Map<ProductEntity>(oModel);
                oProductEntity.Isdeleted = 1;
                _context!.tbProduct!.Add(oProductEntity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                 return false;
            }
        }

        public async Task<ProductViewModel> GetUsingByIdAsync(int id)
        {
            var oProduct = await _context!.tbProduct!.Include(p => p.Category).Include(p => p.Category).AsNoTracking().AsQueryable().Where(a => a!.Id!.Equals(id)).ProjectTo<ProductViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oProduct!;
        }

        public async Task<bool> UpdateProduct(ProductViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var oProductEntity = _mapper.Map<ProductEntity>(oModel);
                oProductEntity.Isdeleted = 1;
                _context!.tbProduct!.Update(oProductEntity).Property(x => x.Id).IsModified = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> DeleteProductAsync(int id, string strMode, int IsActive)
        {
            var oProduct = await _context!.tbProduct!.AsNoTracking().Include(p => p.Category).AsQueryable().Where(p => p!.Id!.Equals(id)).ProjectTo<ProductViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            if (oProduct != null)
            {
                oProduct = BaseData(oProduct, "update");
                var oProductEntity = _mapper.Map<ProductEntity>(oProduct);
                oProductEntity.Isdeleted = strMode != "Active" ? 0 : 1;
                oProductEntity.Isactive = (strMode == "Active" && IsActive == 0) ? 1 : 0;
                _context!.tbProduct!.Update(oProductEntity).Property(x => x.Id).IsModified = false; ;
                await _context.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        private ProductViewModel BaseData(ProductViewModel products, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            products.ProductID = strMode != "update" ? Guid.NewGuid() : products.ProductID;
            products.Isactive = products.IsChecked ? 0 : 1;

            if (strMode == "create")
            {
                products.CreatedBy = user;
                products.CreatedDate = DateTime.Now;
            }

            products.UpdatedDate = DateTime.Now;
            products.UpdatedBy = user;

            return products;
        }
    }
}
