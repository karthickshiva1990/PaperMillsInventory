using System.ComponentModel.DataAnnotations.Schema;

namespace PaperMillsInventory.Models.Entity.Base
{
    public class BaseEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? Id { get; set; }

        public int? Isactive { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int? Isdeleted { get; set; }
    }
}
