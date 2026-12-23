
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Models.Entity.Purchase;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Sales;
using System.Linq;

namespace PaperMillsInventory.Service.Sales
{
    public class SalesDetailService(DatabaseContext _context) : ISalesDetailService
    {
        public async Task<List<DetailEntity?>> GetOldDetailsAsync(Guid purchaseId)
        {
            var oList = await _context.tbDetail.AsNoTracking().AsQueryable().Where(x => x.HeaderID == purchaseId).Distinct().ToListAsync();
            return oList!;
        }

        public async Task<bool?> UpdateSales(List<DetailEntity> oldDetails, List<SalesDetailViewModel> newDetails)
        {
            try
            {
                // 2️⃣ Group old details
                var oldGrouped = oldDetails
                    .GroupBy(d => d!.ProductID!)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(x => x!.Quantity!)
                    );

                // 3️⃣ Group new edited details
                var newGrouped = newDetails
                    .Where(x => !x.IsDeleted) // important if using soft delete
                    .GroupBy(d => d.ProductID)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(x => x.Quantity)
                    );

                // 4️⃣ Get affected product IDs
                var productIds = oldGrouped.Keys
                    .Union(newGrouped.Keys)
                    .ToList();

                var stocks = await _context.tbStock
                    .Where(p => productIds.Contains(p.ProductID))
                    .ToListAsync();

                // 5️⃣ Adjust stock
                foreach (var stock in stocks)
                {
                    oldGrouped.TryGetValue(stock.ProductID, out var oldQty);
                    newGrouped.TryGetValue(stock.ProductID, out var newQty);
                    var difference = newQty - oldQty;
                    stock.Id = stock.Id;
                    stock.ProductID = stock.ProductID;
                    stock.Quantity -= (decimal)difference;

                    _context.tbStock.Update(stock);
                    await _context.SaveChangesAsync();
                }


                var products = await _context.tbProduct
                    .Where(p => productIds.Contains(p.ProductID))
                    .ToListAsync();

                // 5️⃣ Adjust stock
                foreach (var product in products)
                {
                    oldGrouped.TryGetValue(product.ProductID, out var oldQty);
                    newGrouped.TryGetValue(product.ProductID, out var newQty);
                    var difference = newQty - oldQty;
                    product.Quantity -= (decimal)difference;
                    _context!.tbProduct!.Update(product).Property(x => x.Id).IsModified = false;
                    await _context.SaveChangesAsync();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteSalesDetailAsync(List<Guid?> detailIds)
        {
            try
            {
                var dbItems = await _context.tbDetail.Where(x => detailIds.Contains(x.DetailID)).ToListAsync();
                _context.tbDetail.RemoveRange(dbItems);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
