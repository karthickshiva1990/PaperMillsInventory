using PaperMillsInventory.Models.Entity.Base;
using PaperMillsInventory.Models.Entity.Customer;
using PaperMillsInventory.Models.Entity.Product;
using PaperMillsInventory.Models.Entity.Supplier;
using PaperMillsInventory.Models.Entity.TransactionType;
using PaperMillsInventory.Models.Entity.Units;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.Entity.Purchase
{
    public class HeaderEntity : BaseEntity
    {   [Key]
        public Guid HeaderID { get; set; }    

        public Guid? SupplierID { get; set; }

        public Guid? CustomerID { get; set; }

        public DateTime HeaderDate { get; set; }


        public string? HeaderType { get; set; }

        public Guid? TransactionID { get; set; }

        public decimal TotalAmount { get; set; }

        [ForeignKey("TransactionID")]
        public TransactionTypeEntity? TransactionType { get; set; }

        [ForeignKey("SupplierID")]
        public SupplierEntity? Supplier { get; set; }

        [ForeignKey("CustomerID")]
        public CustomerEntity? Customer { get; set; }

        public ICollection<DetailEntity>? Details { get; set; }
    }

    public class DetailEntity
    {
        [Key]
        public int Id { get; set; }
        public Guid DetailID { get; set; }

        public Guid HeaderID { get; set; }
        public Guid ProductID { get; set; }

        public int Unit { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }

        public decimal Cost { get; set; }

        [ForeignKey("HeaderID")]
        public HeaderEntity? Header { get; set; }
        public ProductEntity? Product { get; set; }

        [ForeignKey("Unit")]
        public UnitsEntity? Units { get; set; }
    }
}
