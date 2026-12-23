using PaperMillsInventory.Models.Entity.Base;
using PaperMillsInventory.Models.Entity.Product;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.Entity.Supplier
{
    public class SupplierEntity : BaseEntity
    {
        [Key]
        public Guid? SupplierID { get; set; }

        public string? SupplierName { get; set; }

        public string? Contactnumber { get; set; }

        public string? Email { get; set; }
    }
}
