using PointOfSaleAPI.DomainLayer;
using System;
using System.Collections.Generic;
using System.Text;


namespace Application.Interfaces
{
    public interface IitemRepository : IGenericRepository<Item>
    {
        Task<Item?> GetItemByBarcodeAsync(string barcode, CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetItemsByCategoryIdAsync(int categoryId, CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetAvailableItemsAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetUnavailableItemsAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetByMultipleIDsAsync(IEnumerable<int> itemId, int categoryId, CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetLowStockItemsAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Item>> BarCodeExistsAsync(int threshold, string barcode, CancellationToken ct = default);
    }
}
