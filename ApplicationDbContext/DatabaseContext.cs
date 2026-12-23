using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.Models.Entity.Account;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.Entity.Customer;
using PaperMillsInventory.Models.Entity.Department;
using PaperMillsInventory.Models.Entity.Product;
using PaperMillsInventory.Models.Entity.Purchase;
using PaperMillsInventory.Models.Entity.Stock;
using PaperMillsInventory.Models.Entity.Supplier;
using PaperMillsInventory.Models.Entity.TransactionType;
using PaperMillsInventory.Models.Entity.Units;

namespace PaperMillsInventory.ApplicationDbContext
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }

        public DbSet<SignUpEntity> tbUser { get; set; }

        public DbSet<CategoryEntity> tbCategories { get; set; }

        public DbSet<TransactionTypeEntity> tbTransactionType { get; set; }

        public DbSet<SupplierEntity> tbSupplier { get; set; }

        public DbSet<CustomerEntity> tbCustomer { get; set; }

        public DbSet<UnitsEntity> Unit { get; set; }

        public DbSet<ProductEntity> tbProduct { get; set; }

        public DbSet<HeaderEntity> tbHeader { get; set; }

        public DbSet<DetailEntity> tbDetail { get; set; }

        public DbSet<StockEntity> tbStock { get; set; }

        public DbSet<RoleEntity> tbRole { get; set; }

        public DbSet<DepartmentEntity> tbDepartment { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<HeaderEntity>()
            //.Property(h => h.TotalAmount)
            //.HasColumnType("decimal(18,2)");

        }
    }
}
