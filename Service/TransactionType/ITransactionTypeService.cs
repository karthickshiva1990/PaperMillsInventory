using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.TransactionType;

namespace PaperMillsInventory.Service.TransactionType
{
    public interface ITransactionTypeService
    {
        Task<List<TransactionTypeViewModel>> GetAllListAsync();

        Task<PagedResult<TransactionTypeViewModel>> GetAllListAsync(BaseFilterViewModel filter,int PageNumber,int PageSize);

        Task<TransactionTypeViewModel> GetByIdAsync(int id);

        Task<bool> GetExistingRecords(int? id, string transType = "");

        Task<bool> CreateTransactionType(TransactionTypeViewModel oModel);

        Task<bool> UpdateTransactionType(TransactionTypeViewModel oModel);

        Task<bool> DeleteTransactionType(int id, string strMode, int IsActive);
    }
}
