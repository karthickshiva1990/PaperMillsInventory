using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.ViewModels.TransactionType
{
    public class TransactionTypeViewModel : BaseViewModel
    {
        public Guid? TransactionID { get; set; }

        [DisplayName("Transaction Type")]
        [Required(ErrorMessage = "Transaction Type is required")]
        [StringLength(100,ErrorMessage = "Transaction Type must be between {2} and {1} characters long.", MinimumLength = 3)]
        public string? TransactionType { get; set; }

        [DisplayName("Description")]
        [StringLength(255, ErrorMessage = "Description must be between {2} and {1} characters long.", MinimumLength = 4)]
        public string? Description { get; set; }
    }

    public class TransactionTypeIndexModel : BaseFilterViewModel
    {
        public BaseFilterViewModel Filter { get; set; }
          = new BaseFilterViewModel();

        public PagedResult<TransactionTypeViewModel> Transactions { get; set; }
            = new PagedResult<TransactionTypeViewModel>();
    }
}
