using PointOfSaleAPI.DomainLayer;
using PointOfSaleAPI.DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IStockMovementRepository : IGenericRepository<StockMovement>
    {
        Task<IReadOnlyList<StockMovement>> GetByItemIdAsync(int itemId, CancellationToken ct = default);
        Task<IReadOnlyList<StockMovement>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<IReadOnlyList<StockMovement>> GetByTypeAsync(StockMovementType type, CancellationToken ct = default);
        Task<IReadOnlyList<StockMovement>> GetByUserIdAsync(string userId, CancellationToken ct = default);
    }
}
