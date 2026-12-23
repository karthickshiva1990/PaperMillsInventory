using PaperMillsInventory.Models.Entity.Base;
using PaperMillsInventory.Models.Entity.Product;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.Entity.Category
{
    public class CategoryEntity : BaseEntity
    {
        [Key]
        public Guid? CategoryID { get; set; }

        public string? Category { get; set; }

        public string? Description { get; set; }

        public ICollection<ProductEntity>? Products { get; set; }
    }
}
