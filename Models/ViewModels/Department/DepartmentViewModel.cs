using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Role;

namespace PaperMillsInventory.Models.ViewModels.Department
{
    public class DepartmentViewModel : BaseViewModel
    {
        public Guid DepartID { get; set; }

        public string DepartmentName { get; set; } = null!;

        public string? Description { get; set; }
    }

    public class DepartmentIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<DepartmentViewModel> Departments { get; set; } = new PagedResult<DepartmentViewModel>();
    }
}
