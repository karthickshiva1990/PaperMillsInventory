using PaperMillsInventory.Models.Entity.Base;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.Entity.Supplier;
using PaperMillsInventory.Models.Entity.Units;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.Entity.Product
{
    public class ProductEntity : BaseEntity
    {
        // ✅ PRIMARY KEY
        [Key]
        public Guid ProductID { get; set; }

        public string? Product { get; set; }

        public decimal Quantity { get; set; }

        public int UnitId { get; set; }

        // Foreign Keys
        public Guid? CategoryID { get; set; }

        public double CostPrice { get; set; }
        public double SalesPrice { get; set; }

        public CategoryEntity? Category { get; set; }

        public UnitsEntity? Unit { get; set; }

    }
}
