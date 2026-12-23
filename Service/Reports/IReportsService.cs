using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Reports;

namespace PaperMillsInventory.Service.Reports
{
    public interface IReportsService
    {
        Task<PagedResult<MonthlySalesReportViewModel>> GetAllMontlyListAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<PagedResult<DailySalesReportViewModel>> GetAllDateWiseListAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<PagedResult<ProductReportViewModel>> GetAllProductReportListAsync(BaseFilterViewModel filter, int page, int pageSize);
    }
}
