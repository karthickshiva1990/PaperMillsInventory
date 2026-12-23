using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.Entity.TransactionType;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.TransactionType;

namespace PaperMillsInventory.Service.TransactionType
{
    public class TransactionTypeService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : ITransactionTypeService
    {
        public async Task<List<TransactionTypeViewModel>> GetAllListAsync()
        {
            var oList = await _context.tbTransactionType.AsNoTracking().AsQueryable().Where(a => a.Isdeleted == 1 && a.Isactive == 0).OrderByDescending(a => a.UpdatedDate).ProjectTo<TransactionTypeViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<PagedResult<TransactionTypeViewModel>> GetAllListAsync(BaseFilterViewModel filter, int PageNumber, int PageSize)
        {
            var query = _context.tbTransactionType.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(filter.strSearchTerms))
                query = query.Where(a => a!.TransactionType!.ToLower().Contains(filter.strSearchTerms) || a!.Description!.ToLower().Contains(filter.strSearchTerms));

            if (filter.CreatedDate.HasValue)
            {
                var startDate = filter.CreatedDate.Value.Date.AddHours(0).AddMinutes(0).AddSeconds(0);
                var endDate = filter.CreatedDate.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                query = query.Where(a => a.CreatedDate >= startDate && a.CreatedDate <= endDate);
            }

            query = query.Where(a => a.Isactive == (filter.IsActive == true ? 0 : 1));

            query = query.Where(a => a.Isdeleted == 1);

            query = filter.SortColumn switch
            {
                "Name" => filter.SortDirection == "asc" ? query.OrderBy(a => a.TransactionType) : query.OrderByDescending(a => a.TransactionType),
                "Description" => filter.SortDirection == "asc" ? query.OrderBy(a => a.Description) : query.OrderByDescending(a => a.Description),
                "CreatedDate" => filter.SortDirection == "asc" ? query.OrderBy(a => a.CreatedDate) : query.OrderByDescending(a => a.CreatedDate),
                _ => filter.SortDirection == "asc" ? query.OrderBy(a => a.UpdatedDate) : query.OrderByDescending(a => a.UpdatedDate)
            };

            var totalRecords = await query.CountAsync();

            var transactions = await query
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ProjectTo<TransactionTypeViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();


            return new PagedResult<TransactionTypeViewModel>
            {
                PageNumber = PageNumber,
                PageSize = PageSize,
                TotalRecords = totalRecords,
                Items = transactions
            };
        }

        public async Task<bool> GetExistingRecords(int? id, string transType = "")
        {
            var otransTypeList = await _context.tbTransactionType.AsNoTracking().Where(a => a!.TransactionType!.Equals(transType) && a.Isdeleted == 1 && a.Isactive == 0).ToListAsync();

            if (id != null)
            {
                otransTypeList = otransTypeList.Where(a => a.Id != id).ToList();
            }

            return otransTypeList.Count > 0;
        }

        public async Task<bool> CreateTransactionType(TransactionTypeViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oTransactionTypeEntity = _mapper.Map<TransactionTypeEntity>(oModel);
                oTransactionTypeEntity.Isdeleted = 1;
                _context.tbTransactionType.Add(oTransactionTypeEntity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<TransactionTypeViewModel> GetByIdAsync(int id)
        {
            var otransType = await _context.tbTransactionType.Where(a => a.Id.Equals(id)).ProjectTo<TransactionTypeViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return otransType!;
        }

        public async Task<bool> UpdateTransactionType(TransactionTypeViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var otransTypeEntity = _mapper.Map<TransactionTypeEntity>(oModel);
                otransTypeEntity.Isdeleted = 1;
                _context.tbTransactionType.Update(otransTypeEntity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteTransactionType(int id, string strMode, int IsActive)
        {
            var otransTypeEntity = await _context.tbTransactionType.AsNoTracking().Where(p => p.Id.Equals(id)).SingleOrDefaultAsync();
            if (otransTypeEntity != null)
            {
                if (strMode != "Active")
                {
                    otransTypeEntity.Isdeleted = 0;
                }

                otransTypeEntity.Isactive = IsActive == 0 ? 1 : 0;
                otransTypeEntity.UpdatedBy = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
                otransTypeEntity.UpdatedDate = DateTime.Now;
                _context.tbTransactionType.Update(otransTypeEntity!);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        private TransactionTypeViewModel BaseData(TransactionTypeViewModel transType, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            transType.TransactionID = strMode != "update" ? Guid.NewGuid() : transType.TransactionID;
            transType.Isactive = transType.IsChecked ? 0 : 1;
            if (strMode == "create")
            {
                transType.CreatedBy = user;
                transType.CreatedDate = DateTime.Now;
            }

            transType.UpdatedDate = DateTime.Now;
            transType.UpdatedBy = user;

            return transType;
        }
    }
}
