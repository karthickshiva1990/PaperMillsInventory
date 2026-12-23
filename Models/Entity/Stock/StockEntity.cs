using PaperMillsInventory.Models.Entity.Product;
using PaperMillsInventory.Models.ViewModels.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.Entity.Stock
{
    public class StockEntity 
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? Id { get; set; }

        public Guid ProductID { get; set; }

        public decimal Quantity { get; set; }

        public string? createdby { get; set; }

        public DateTime? createddate { get; set; }

        public string? updatedby { get; set; }

        public DateTime? updateddate { get; set; }

        [ForeignKey("ProductID")]
        public ProductEntity? Product { get; set; }

    }
}
