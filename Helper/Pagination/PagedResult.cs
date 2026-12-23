using PaperMillsInventory.Models.ViewModels.Stock;

namespace PaperMillsInventory.Helper.Pagination
{
    public class PagedResult<T> : PagedResultBase
    {
        public List<T>? Items { get; set; }

    }
}
