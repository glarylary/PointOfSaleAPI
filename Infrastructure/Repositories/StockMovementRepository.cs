using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using PointOfSaleAPI.DomainLayer;
using PointOfSaleAPI.DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class StockMovementRepository(PosDbContext db)
        : GenericRepository<StockMovement>(db), IStockMovementRepository
    {
        public async Task<IReadOnlyList<StockMovement>> GetByItemIdAsync(int itemId, CancellationToken ct = default)
        {
            return await _db.StockMovements
                .Where(sm => sm.ItemId == itemId)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<StockMovement>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            return await _db.StockMovements
                .Where(sm => sm.Timestamp >= from && sm.Timestamp <= to)
                .OrderByDescending(sm => sm.Timestamp)
                .ToListAsync(ct);
                
        }

        public async Task<IReadOnlyList<StockMovement>> GetByTypeAsync(StockMovementType type, CancellationToken ct = default)
        {
            return await _db.StockMovements
                .Where(sm => sm.Type == type)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<StockMovement>> GetByUserIdAsync(string userId, CancellationToken ct = default)
        {
            return await _db.StockMovements
                .Where(sm => sm.UserId == userId)
                .ToListAsync(ct);
        }
    }
}
