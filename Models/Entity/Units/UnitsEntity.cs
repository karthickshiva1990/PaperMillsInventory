using PaperMillsInventory.Models.Entity.Base;

namespace PaperMillsInventory.Models.Entity.Units
{
    public class UnitsEntity : BaseEntity
    {
        public string UnitName { get; set; } = null!;
        public string UnitCode { get; set; } = null!;
        public string UnitType { get; set; } = null!;
    }
}
