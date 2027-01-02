using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.Interfaces
{
    public interface IItemService
    {
        Task<IReadOnlyList<ItemDto>> GetAllAsync(CancellationToken ct = default);
        Task<ItemDto?> GetByBarcodeAsync(string barcode, CancellationToken ct = default);
        Task<ItemDto> CreateAsync(CreateItemRequest request, string userId, CancellationToken ct = default);
        Task<ItemDto> UpdateAsync(int id, UpdateItemRequest request, CancellationToken ct = default);
    }
}
