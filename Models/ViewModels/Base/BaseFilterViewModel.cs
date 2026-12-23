using Microsoft.AspNetCore.Mvc.Rendering;

namespace PaperMillsInventory.Models.ViewModels.Base
{
    public class BaseFilterViewModel
    {
        public string? strSearchTerms { get; set; }

        public DateTime? CreatedDate { get; set; }

        public bool IsActive { get; set; }

        public bool Isdeleted { get; set; }

        public bool IsExpanded { get; set; }

        public int Year { get; set; }

        // 🔽 SORTING
        public string SortColumn { get; set; } = "UpdatedDate";
        public string SortDirection { get; set; } = "desc";

        

        public bool HasAnyFilter()
        {
            return
                !string.IsNullOrWhiteSpace(strSearchTerms) ||
                CreatedDate.HasValue ||
                IsActive == false;   // IMPORTANT
        }
    }
}
