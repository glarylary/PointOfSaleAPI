using PointOfSaleAPI.DomainLayer;
using System;
using System.Collections.Generic;
using System.Text;


namespace Application.Interfaces
{
    public interface IItemRepository : IGenericRepository<Item>
    {
        Task<Item?> GetItemByBarcodeAsync(string barcode, CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetItemsByCategoryIdAsync(int categoryId, CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetAvailableItemsAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetUnavailableItemsAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetByMultipleIDsAsync(IEnumerable<int> itemId, CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetLowStockItemsAsync(CancellationToken ct = default);
        Task<bool> BarCodeExistsAsync(string barcode, CancellationToken ct = default);
        Task<IReadOnlyList<Item>> GetAllWithCategoryAsync(CancellationToken ct = default);
        
    }
}
