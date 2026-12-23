using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.TransactionType;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PaperMillsInventory.Service.Category
{
    public class CategoryService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : ICategoryService
    {
        public async Task<List<CategoryViewModel>> GetAllListAsync()
        {
            var oList = await _context.tbCategories.AsNoTracking().AsQueryable().Where(x => x.Isdeleted == 1 && x.Isactive==0).Distinct().OrderBy(a => a.Category).ProjectTo<CategoryViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<PagedResult<CategoryViewModel>> GetDataAllListAsync(BaseFilterViewModel filter, int PageNumber, int PageSize)
        {
            var query = _context.tbCategories.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.strSearchTerms))
                query = query.Where(x => x!.Category!.ToLower().Contains(filter.strSearchTerms) 
                || x!.Description!.ToLower().Contains(filter.strSearchTerms));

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
                    ? query.OrderBy(x => x.Category) : query.OrderByDescending(x => x.Category),

                "Description" => filter.SortDirection == "asc"
                   ? query.OrderBy(x => x.Description)
                   : query.OrderByDescending(x => x.Description),

                "CreatedDate" => filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.CreatedDate)
                    : query.OrderByDescending(x => x.CreatedDate),

                _ =>  filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.UpdatedDate)
                    : query.OrderByDescending(x => x.UpdatedDate),
            };

            var totalRecords = await query.CountAsync();

            var categories = await query
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ProjectTo<CategoryViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();


            return new PagedResult<CategoryViewModel>
            {
                PageNumber = PageNumber,
                PageSize = PageSize,
                TotalRecords = totalRecords,
                Items = categories
            };
        }

        public async Task<bool> GetExistingRecords(int? id, string categoryName = "")
        {
            var oCategoryList = await _context.tbCategories.AsNoTracking().Where(a => a!.Category!.Contains(categoryName) && a.Isdeleted == 1 && a.Isactive==0).ToListAsync();

            if (id != null)
            {
                oCategoryList = oCategoryList.Where(a => a.Id != id).ToList();
            }

            return oCategoryList.Count > 0;
        }

        public async Task<bool> CreateCategory(CategoryViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oCategoryEntity = _mapper.Map<CategoryEntity>(oModel);
                oCategoryEntity.Isdeleted = 1;
                _context.tbCategories.Add(oCategoryEntity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<CategoryViewModel> GetUsingByIdAsync(int id)
        {
            var oCategory = await _context.tbCategories.Where(a => a.Id.Equals(id)).ProjectTo<CategoryViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oCategory!;
        }

        public async Task<bool> UpdateCategory(CategoryViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var oCategoryEntity = _mapper.Map<CategoryEntity>(oModel);
                oCategoryEntity.Isdeleted = 1;
                _context.tbCategories.Update(oCategoryEntity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id, string strMode, int IsActive)
        {
            var oCategory = await _context.tbCategories.AsNoTracking().Where(p => p.Id.Equals(id)).SingleOrDefaultAsync();
            if (oCategory != null)
            {
                if (strMode != "Active")
                {
                    oCategory.Isdeleted = 0;
                }

                oCategory.Isactive = IsActive == 0 ? 1 : 0;
                oCategory.UpdatedBy = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
                oCategory.UpdatedDate = DateTime.Now;
                _context.tbCategories.Update(oCategory!);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        private CategoryViewModel BaseData(CategoryViewModel category, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            category.CategoryID = strMode != "update" ? Guid.NewGuid() : category.CategoryID;
            category.Isactive = category.IsChecked ? 0 : 1;

            if (strMode == "create")
            {
                category.CreatedBy = user;
                category.CreatedDate = DateTime.Now;
            }

            category.UpdatedDate = DateTime.Now;
            category.UpdatedBy = user;

            return category;
        }
    }
}
