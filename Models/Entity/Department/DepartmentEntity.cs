using PaperMillsInventory.Models.Entity.Base;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.Entity.Department
{
    public class DepartmentEntity : BaseEntity
    {
        [Key]
        public Guid DepartID { get; set; }

        public string DepartmentName { get; set; } = null!;

        public string? Description { get; set; }
    }
}
