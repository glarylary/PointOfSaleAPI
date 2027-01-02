using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using PointOfSaleAPI.DomainLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ItemRepository(PosDbContext db)
        : GenericRepository<Item>(db), IItemRepository
    {
        public async Task<Item?> GetItemByBarcodeAsync(string barcode, CancellationToken ct = default) =>
            await set.FirstOrDefaultAsync(i => i.Barcode == barcode, ct);

        public async Task<IReadOnlyList<Item>> GetItemsByCategoryIdAsync(int categoryId, CancellationToken ct = default) =>
            await set.Where(i => i.CategoryId == categoryId).ToListAsync(ct);

        public async Task<IReadOnlyList<Item>> GetAvailableItemsAsync(CancellationToken ct = default) =>
            await set.Where(i => i.IsAvailable).ToListAsync(ct);

        public async Task<IReadOnlyList<Item>> GetUnavailableItemsAsync(CancellationToken ct = default) =>
            await set.Where(i => !i.IsAvailable).ToListAsync(ct);

        public async Task<IReadOnlyList<Item>> GetByMultipleIDsAsync(IEnumerable<int> itemId, CancellationToken ct = default) =>
            await set.Where(i => itemId.Contains(i.Id)).ToListAsync(ct);

        public async Task<IReadOnlyList<Item>> GetLowStockItemsAsync(CancellationToken ct = default) =>
            await set.AsNoTracking().Where(i => i.IsAvailable && i.Quantity <= i.LowStockThreshold)
                                    .OrderBy(i => i.Quantity)
                                    .ToListAsync(ct);
        public async Task<bool> BarCodeExistsAsync(string barcode, CancellationToken ct = default) =>
            await set.AnyAsync(i => i.Barcode == barcode, ct);

        public async Task<IReadOnlyList<Item>> GetAllWithCategoryAsync(CancellationToken ct = default) =>
            await set.AsNoTracking()
            .Include(i => i.Category)
            .ToListAsync(ct);
    }
}
