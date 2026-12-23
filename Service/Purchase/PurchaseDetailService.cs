using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.Entity.Product;
using PaperMillsInventory.Models.Entity.Purchase;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Purchase;

namespace PaperMillsInventory.Service.Purchase
{
    public class PurchaseDetailService(DatabaseContext _context, IMapper _mapper) : IPurchaseDetailService
    {

        public async Task<List<PurchaseDetailViewModel>> GetAllListAsync(Guid? ProductId)
        {
            var oList = await _context.tbDetail.AsNoTracking().AsQueryable().Include(a => a.Header).Include(a => a.Product).Where(a => a!.Header!.Isdeleted == 1 && a!.Header!.Isactive == 0 && a.ProductID == ProductId).OrderBy(a => a.Product).ProjectTo<PurchaseDetailViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return oList;
        }

        public async Task<List<DetailEntity?>> GetOldDetailsAsync(Guid purchaseId)
        {
            var oList = await _context.tbDetail.AsNoTracking().AsQueryable().Where(x => x.HeaderID == purchaseId).Distinct().ToListAsync();
            return oList!;
        }


        public async Task<bool?> UpdatePurchase(List<DetailEntity> oldDetails, List<PurchaseDetailViewModel> newDetails)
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
                    stock.Quantity += (decimal)difference;

                    _context.tbStock.Update(stock);
                    await _context.SaveChangesAsync();
                }

                var products = await _context.tbProduct
                    .Where(p => productIds.Contains(p.ProductID))
                    .ToListAsync();

                // 5️⃣ Adjust stock
                foreach (var product in products)
                {
                    var cost = await _context.tbDetail.Where(d => d.ProductID == product.ProductID && d!.Header!.HeaderType == "PUR").OrderByDescending(d => d!.Header!.HeaderDate)
                               .Select(d => d.Cost).FirstOrDefaultAsync();

                    oldGrouped.TryGetValue(product.ProductID, out var oldQty);
                    newGrouped.TryGetValue(product.ProductID, out var newQty);
                    var difference = newQty - oldQty;
                    product.Quantity += (decimal)difference;
                    product.CostPrice = (double)cost;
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


        public async Task<bool> DeletePurchaseDetailAsync(List<Guid?> detailIds)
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
