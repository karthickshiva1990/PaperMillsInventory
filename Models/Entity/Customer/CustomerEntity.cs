using PaperMillsInventory.Models.Entity.Base;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.Entity.Customer
{
    public class CustomerEntity : BaseEntity
    {
        [Key]
        public Guid CustomerID { get; set; }

        public string? CustomerName { get; set; }

        public string? Contactnumber { get; set; }

        public string? Address { get; set; }

    }
}
