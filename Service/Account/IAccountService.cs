using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Account;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Role;

namespace PaperMillsInventory.Service.Account
{
    public interface IAccountService
    {
        Task<List<SignUpViewModel>> GetAllListAsync();

        Task<SignUpViewModel> GetUserById(Guid? userId);

        Task<bool> GetExistingRecords(int? id, string username = "");

        Task<SignUpViewModel> GetUserByEmail(string userEmail);

        Task<SignUpViewModel?> Login(string username, string password);

        Task<string> ForgotOtpUpdate(Guid? userID);


        Task<PagedResult<SignUpViewModel>> GetAllAsync(BaseFilterViewModel filter, int page, int pageSize);

        Task<bool> CreateUserAsync(SignUpViewModel oModel);

        Task<SignUpViewModel> GetUsingByIdAsync(int id);

        Task<bool> UpdateUserAsync(SignUpViewModel oModel);

        Task<string> UpdatePassword(Guid? userID, string passWord);

        Task<bool> DeleteUserAsync(int id, string strMode, int IsActive);
    }
}
