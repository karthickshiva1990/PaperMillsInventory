using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;

namespace PaperMillsInventory.Models.ViewModels.Role
{
    public class RoleViewModel : BaseViewModel
    {
        public Guid RoleID { get; set; }

        public string Role { get; set; }

        public string? Description { get; set; }
    }

    public class RoleIndexViewModel: BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<RoleViewModel> Roles { get; set; } = new PagedResult<RoleViewModel>();
    }
}
