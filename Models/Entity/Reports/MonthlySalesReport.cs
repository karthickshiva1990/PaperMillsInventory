using PaperMillsInventory.Models.Entity.Product;

namespace PaperMillsInventory.Models.Entity.Reports
{
    public class MonthlySalesReport
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Profit { get; set; }
    }

    public class DailySalesReport
    {
        public DateTime SalesDate { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Profit { get; set; }
    }

    public class ProductReport
    {
        public Guid ProductID { get; set; }
        public string? Product { get; set; }

        public decimal SoldQty { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Profit { get; set; }

       public ProductEntity? Products { get; set; }
    }
}
