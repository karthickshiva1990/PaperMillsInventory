using PaperMillsInventory.Models.Entity.Base;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.Entity.TransactionType
{
    public class TransactionTypeEntity : BaseEntity
    {
        [Key]
        public Guid TransactionID { get; set; }

        public string? TransactionType { get; set; }

        public string? Description { get; set; }
    }
}
