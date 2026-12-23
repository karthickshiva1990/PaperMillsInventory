using AutoMapper;
using AutoMapper.QueryableExtensions;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Reports;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Reports;

namespace PaperMillsInventory.Service.Reports
{
    public class ReportsService(DatabaseContext _context, IMapper _mapper) : IReportsService
    {
        public async Task<PagedResult<DailySalesReportViewModel>> GetAllDateWiseListAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            var query = _context.tbDetail.Where(d => d.Header!.HeaderType == "SAL" && d.Header.Isdeleted == 1);

            if (filter.CreatedDate.HasValue)
            {
                var fromDate = filter.CreatedDate.Value.Date;
                var toDate = filter.CreatedDate.Value.Date.AddDays(1);
                query = query.Where(d => d.Header!.HeaderDate >= fromDate && d.Header.HeaderDate < toDate);
            }

            // Grouping
            var groupedQuery = query
                .GroupBy(d => d.Header!.HeaderDate.Date)
                .Select(g => new DailySalesReport
                {
                    SalesDate = g.Key,
                    TotalSales = Math.Round(g.Sum(x => x.Amount), 2),
                    TotalCost = Math.Round(g.Sum(x => x.Quantity * x.Cost), 2),
                    Profit = Math.Round(
                        g.Sum(x => x.Amount - (x.Quantity * x.Cost)), 2)
                });

            var totalRecords = await groupedQuery.CountAsync();

            groupedQuery = filter.SortColumn switch
            {
                "TotalSales" => filter.SortDirection == "asc" ? groupedQuery.OrderBy(a => a!.TotalSales) : groupedQuery.OrderByDescending(a => a!.TotalSales),
                "TotalCost" => filter.SortDirection == "asc" ? groupedQuery.OrderBy(a => a!.TotalCost) : groupedQuery.OrderByDescending(a => a!.TotalCost),
                "Profit" => filter.SortDirection == "asc" ? groupedQuery.OrderBy(a => a!.Profit) : groupedQuery.OrderByDescending(a => a!.Profit),
                _ => filter.SortDirection == "asc" ? groupedQuery.OrderBy(a => a.SalesDate) : groupedQuery.OrderByDescending(a => a.SalesDate)
            };

            var oList = await groupedQuery.Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ProjectTo<DailySalesReportViewModel>(_mapper.ConfigurationProvider).ToListAsync();

            return new PagedResult<DailySalesReportViewModel>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Items = oList
            };
        }

        public async Task<PagedResult<MonthlySalesReportViewModel>> GetAllMontlyListAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            try
            {
                DateTime today = filter.CreatedDate.HasValue == true ? filter.CreatedDate.Value.Date : DateTime.Today;
                DateTime firstDayCurrentMonth = new DateTime(today.Year, today.Month, 1);
                DateTime startDate = firstDayCurrentMonth.AddMonths(-11);
                DateTime endDate = firstDayCurrentMonth.AddMonths(1);

                var query = _context.tbDetail.Where(d => d.Header!.HeaderType == "SAL"
                && d.Header.Isdeleted == 1 && d.Header.HeaderDate >= startDate && d.Header.HeaderDate < endDate)
                        .GroupBy(d => new { Year = d.Header!.HeaderDate.Year, Month = d.Header.HeaderDate.Month })
                   .Select(g => new MonthlySalesReport
                   {
                       Year = g.Key.Year,
                       Month = g.Key.Month,
                       TotalSales = g.Sum(x => x.Amount),
                       TotalCost = Math.Round(g.Sum(x => x.Quantity * x.Cost), 2),
                       Profit = Math.Round(g.Sum(x => x.Amount - (x.Quantity * x.Cost)), 2)
                   });

                // Total records before paging
                var totalRecords = await query.CountAsync();

                query = filter.SortColumn switch
                {
                    "Month" => filter.SortDirection == "asc" ? query.OrderBy(a => a.Month) : query.OrderByDescending(a => a.Month),
                    "TotalSales" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.TotalSales) : query.OrderByDescending(a => a!.TotalSales),
                    "TotalCost" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.TotalCost) : query.OrderByDescending(a => a!.TotalCost),
                    "Profit" => filter.SortDirection == "asc" ? query.OrderBy(a => a!.Profit) : query.OrderByDescending(a => a!.Profit),
                    _ => filter.SortDirection == "asc" ? query.OrderBy(a => a.Year) : query.OrderByDescending(a => a.Year)
                };

                var oList = await query.Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ProjectTo<MonthlySalesReportViewModel>(_mapper.ConfigurationProvider).ToListAsync(); ;

                return new PagedResult<MonthlySalesReportViewModel>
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
                return new PagedResult<MonthlySalesReportViewModel>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalRecords = 100,
                    Items = null!
                };
            }
        }

        public async Task<PagedResult<ProductReportViewModel>> GetAllProductReportListAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            try
            {
                var query = _context.tbDetail.Include(a => a.Product).Where(d => d.Header!.HeaderType == "SAL" && d.Header.Isdeleted == 1);

                if (!string.IsNullOrWhiteSpace(filter.strSearchTerms))
                    query = query.Where(x => x!.Product!.Product!.ToLower().Contains(filter.strSearchTerms));

                var resultQuery = query.GroupBy(d => new
                {
                    d.ProductID,
                    d.Product!.Product
                }).Select(a => new ProductReport
                {
                    ProductID = a.Key.ProductID,
                    Product = a!.Key!.Product!,
                    SoldQty = Math.Round(a.Sum(x => x.Quantity), 2),
                    TotalSales = Math.Round(a.Sum(x => x.Amount), 2),
                    TotalCost = Math.Round(a.Sum(x => x.Quantity * x.Cost), 2),
                    Profit = Math.Round(a.Sum(x => x.Amount - (x.Quantity * x.Cost)), 2)
                });

                var totalRecords = await resultQuery.CountAsync();

                resultQuery = filter.SortColumn switch
                {
                    "SoldQty" => filter.SortDirection == "asc" ? resultQuery.OrderBy(a => a!.SoldQty) : resultQuery.OrderByDescending(a => a!.SoldQty),
                    "TotalSales" => filter.SortDirection == "asc" ? resultQuery.OrderBy(a => a!.TotalSales) : resultQuery.OrderByDescending(a => a!.TotalSales),
                    "TotalCost" => filter.SortDirection == "asc" ? resultQuery.OrderBy(a => a!.TotalCost) : resultQuery.OrderByDescending(a => a!.TotalCost),
                    "Profit" => filter.SortDirection == "asc" ? resultQuery.OrderBy(a => a!.Profit) : resultQuery.OrderByDescending(a => a!.Profit),
                    _ => filter.SortDirection == "asc" ? resultQuery.OrderBy(a => a.Product) : resultQuery.OrderByDescending(a => a.Product)
                };

                var oList = await resultQuery.Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ProjectTo<ProductReportViewModel>(_mapper.ConfigurationProvider).ToListAsync();

                return new PagedResult<ProductReportViewModel>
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
                return new PagedResult<ProductReportViewModel>
                {
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalRecords = 100,
                    Items = null!
                };
            }
        }
    }
}
