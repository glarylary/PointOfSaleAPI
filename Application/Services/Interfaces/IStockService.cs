using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.Interfaces
{
    public interface IStockService
    {
        Task<ItemDto> RestockAsync(int itemId, RestockRequest request, string userId,
                                   CancellationToken ct = default);
        Task<ItemDto> CorrectAsync(int itemId, CorrectStockRequest request, string userId,
                                   CancellationToken ct = default);
    }
}
