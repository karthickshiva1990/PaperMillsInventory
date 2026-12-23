using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Customer;
using PaperMillsInventory.Models.Entity.Supplier;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Customer;
using PaperMillsInventory.Models.ViewModels.Supplier;

namespace PaperMillsInventory.Service.Customer
{
    public class CustomerService(DatabaseContext _context, IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : ICustomerService
    {
        public async Task<List<CustomerViewModel>> GetAllListAsync()
        {
            var oList = await _context.tbCustomer.AsNoTracking().AsQueryable().Where(a => a.Isdeleted == 1 && a.Isactive==0).Distinct().OrderBy(a => a.CustomerName).ProjectTo<CustomerViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<PagedResult<CustomerViewModel>> GetAllListAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            var query = _context.tbCustomer.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(filter.strSearchTerms))
                query = query.Where(a => a!.CustomerName!.ToLower().Contains(filter.strSearchTerms.ToLower())
                                     || a!.Contactnumber!.ToLower().Contains(filter.strSearchTerms.ToLower())
                                     || a!.Address!.ToLower().Contains(filter.strSearchTerms.ToLower()));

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
                "Name" => filter.SortDirection == "asc" ? query.OrderBy(a => a.CustomerName) : query.OrderByDescending(a => a.CustomerName),
                "ContactNo" => filter.SortDirection == "asc" ? query.OrderBy(a => a.Contactnumber) : query.OrderByDescending(a => a.Contactnumber),
                "Address" => filter.SortDirection == "asc" ? query.OrderBy(a => a.Address) : query.OrderByDescending(a => a.Address),
                "CreatedDate" => filter.SortDirection == "asc" ? query.OrderBy(a => a.CreatedDate) : query.OrderByDescending(a => a.CreatedDate),
                _ => filter.SortDirection == "asc" ? query.OrderBy(a => a.UpdatedDate) : query.OrderByDescending(a => a.UpdatedDate)
            };

            var oList = await query.Skip((page - 1) * pageSize).Take(pageSize).ProjectTo<CustomerViewModel>(_mapper.ConfigurationProvider).ToListAsync();

            return new PagedResult<CustomerViewModel>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Items = oList
            };
        }

        public async Task<bool> GetByExistingRecords(int? id, string name, string contactNo)
        {
            var oCustomers = await _context.tbCustomer.AsNoTracking().Where(a => a!.CustomerName!.ToLower().Equals(name.ToLower()) && a!.Contactnumber!.ToLower().Equals(contactNo) && a.Isdeleted == 1 && a.Isactive == 0).ToListAsync();

            if(id!=null)
            {
                oCustomers = oCustomers.Where(a => a.Id != id).ToList();
            }

            return oCustomers.Count() > 0;
        }


        public async Task<bool> CreateCustomerAsync(CustomerViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oCustomerEntity = _mapper.Map<CustomerEntity>(oModel);
                oCustomerEntity.Isdeleted = 1;
                _context.tbCustomer.Add(oCustomerEntity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<CustomerViewModel> GetByIdAsync(int id)
        {
            var oCustomer = await _context.tbCustomer.AsNoTracking().Where(a=>a.Id.Equals(id)).ProjectTo<CustomerViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oCustomer!;
        }

        public async Task<bool> UpdateCustomerAsync(CustomerViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var oCustomerEntity = _mapper.Map<CustomerEntity>(oModel);
                oCustomerEntity.Isdeleted = 1;
                _context.tbCustomer.Update(oCustomerEntity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteCustomerAsync(int id, string strMode, int IsActive)
        {
            var oCustomer = await _context.tbCustomer.AsNoTracking().Where(p => p.Id.Equals(id)).SingleOrDefaultAsync();
            if (oCustomer != null)
            {
                if (strMode != "Active")
                {
                    oCustomer.Isdeleted = 0;
                }

                oCustomer.Isactive = IsActive == 0 ? 1 : 0;
                oCustomer.UpdatedBy = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
                oCustomer.UpdatedDate = DateTime.Now;
                _context.tbCustomer.Update(oCustomer);
                await _context.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        private CustomerViewModel BaseData(CustomerViewModel customer, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            customer.CustomerID = strMode != "update" ? Guid.NewGuid() : customer.CustomerID;
            customer.Isactive = customer.IsChecked ? 0 : 1;

            if (strMode == "create")
            {
                customer.CreatedBy = user;
                customer.CreatedDate = DateTime.Now;
            }

            customer.UpdatedDate = DateTime.Now;
            customer.UpdatedBy = user;

            return customer;
        }

    }
}
