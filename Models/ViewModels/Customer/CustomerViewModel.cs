using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.ViewModels.Customer
{
    public class CustomerViewModel : BaseViewModel
    {
        public Guid? CustomerID { get; set; }

        [DisplayName("Customer Name")]
        [Required(ErrorMessage ="Customer Name is required")]
        [StringLength(100,ErrorMessage = "Customer Name must be between {2} and {1} characters long.", MinimumLength =5)]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Contact No. is required")]
        [DisplayName("Contact No.")]
        [StringLength(15, ErrorMessage = "Contact No. must be between {2} and {1} characters long.", MinimumLength = 10)]
        public string? Contactnumber { get; set; }

        [DisplayName("Address.")]
        [StringLength(1000, ErrorMessage = "Address must be between {2} and {1} characters long.", MinimumLength = 10)]
        public string? Address { get; set; }
    }
    //public class CustomerListViewModel
    //{
    //    public Guid CustomerID { get; set; }

    //    public string? CustomerName { get; set; }

    //    public string? Contactnumber { get; set; }

    //    public string? Address { get; set; }
    //}

    public class CustomerIndexViewModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; } = new BaseFilterViewModel();

        public PagedResult<CustomerViewModel> Customers { get; set; } = new PagedResult<CustomerViewModel>();
    }
}
