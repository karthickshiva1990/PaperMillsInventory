using PaperMillsInventory.Models.Entity.Base;
using System.ComponentModel.DataAnnotations;

namespace PaperMillsInventory.Models.Entity.Account
{
    public class RoleEntity : BaseEntity
    {
        [Key]
        public Guid RoleID { get; set; }

        public string Role { get; set; } = null!;

        public string? Description { get; set; }
    }
}
