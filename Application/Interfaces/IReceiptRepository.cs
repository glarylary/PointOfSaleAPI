using PointOfSaleAPI.DomainLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IReceiptRepository : IGenericRepository<Receipt>
    {
        Task<Receipt?> GetWithItemsAsync(int id, CancellationToken ct = default);
        Task<IReadOnlyList<Receipt>> GetReceiptsByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken ct = default);
        Task<IReadOnlyList<Receipt>> GetReceiptByUserIDAsync(string userId, CancellationToken ct = default);
        Task<IReadOnlyList<Receipt>> GetReceiptsByItemIdAsync(int itemId, CancellationToken ct = default);
        Task<IReadOnlyList<Receipt>> GetReceiptByCatagoryIdAsync(int categoryId, CancellationToken ct = default);

    }
}
