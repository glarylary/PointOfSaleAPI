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
        : GenericRepository<Item>(db), IitemRepository
    {
        public async Task<Item?> GetItemByBarcodeAsync(string barcode, CancellationToken ct = default) =>
            await set.FirstOrDefaultAsync(i => i.barcode == barcode, ct);

        public async Task<IReadOnlyList<Item>> GetItemsByCategoryIdAsync(int categoryId, CancellationToken ct = default) =>
            await set.Where(i => i.CategoryId == categoryId).ToListAsync(ct);

        public async Task<IReadOnlyList<Item>> GetAvailableItemsAsync(CancellationToken ct = default) =>
            await set.Where(i => i.IsAvailable).ToListAsync(ct);

        public async Task<IReadOnlyList<Item>> GetUnavailableItemsAsync(CancellationToken ct = default) =>
            await set.Where(i => !i.IsAvailable).ToListAsync(ct);

        public async Task<IReadOnlyList<Item>> GetByMultipleIDsAsync(IEnumerable<int> itemId, int categoryId, CancellationToken ct = default) =>
            await set.Where(i => itemId.Contains(i.Id) && i.CategoryId == categoryId).ToListAsync(ct);

        public async Task<IReadOnlyList<Item>> GetLowStockItemsAsync(CancellationToken ct = default) =>
            await set.AsNoTracking().Where(i => i.IsAvailable && i.Quantity <= i.LowStockThreshold)
                                    .OrderBy(i => i.Quantity)
                                    .ToListAsync(ct);
        public async Task<IReadOnlyList<Item>> BarCodeExistsAsync(int threshold, string barcode, CancellationToken ct = default) =>
            await set.AsNoTracking().Where(i => i.barcode == barcode && i.Quantity <= threshold)
                                    .OrderBy(i => i.Quantity)
                                    .ToListAsync(ct);
    }
}
