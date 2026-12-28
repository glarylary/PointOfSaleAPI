using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using PointOfSaleAPI.DomainLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ReceiptRepository(PosDbContext db)
        : GenericRepository<Receipt>(db), IReceiptRepository
    {
        public async Task<Receipt?> GetWithItemsAsync(int id, CancellationToken ct = default)
        {
            return await _db.Receipts
                .Include(r => r.ReceiptItems)
                .ThenInclude(ri => ri.Item)
                .FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public async Task<IReadOnlyList<Receipt>> GetReceiptsByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken ct = default)
        {
            return await _db.Receipts
                .Where(r => r.CreatedAt >= startDate && r.CreatedAt <= endDate)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Receipt>> GetReceiptByUserIDAsync(string userId, CancellationToken ct = default)
        {
            return await _db.Receipts
                .Where(r => r.UserId == userId)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Receipt>> GetReceiptsByItemIdAsync(int itemId, CancellationToken ct = default)
        {
            return await _db.Receipts
                .Where(r => r.ReceiptItems.Any(ri => ri.ItemId == itemId))
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Receipt>> GetReceiptByCatagoryIdAsync(int categoryId, CancellationToken ct = default)
        {
            return await _db.Receipts
                .Where(r => r.ReceiptItems.Any(ri => ri.Item.CategoryId == categoryId))
                .ToListAsync(ct);
        }
    }
}
