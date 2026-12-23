using PaperMillsInventory.Models.Entity.Base;
using PaperMillsInventory.Models.Entity.Department;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.Entity.Account
{
    public class SignUpEntity : BaseEntity
    {
        public Guid UserID { get; set; }

        public string UserName { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Password { get; set; }

        public Guid? RoleID { get; set; } 

        public string? ForgotOTP { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public Guid? DepartID { get; set; }

        [ForeignKey("RoleID")]
        public RoleEntity? Role { get; set; }

        [ForeignKey("DepartID")]
        public DepartmentEntity? Department { get; set; }

    }
}
