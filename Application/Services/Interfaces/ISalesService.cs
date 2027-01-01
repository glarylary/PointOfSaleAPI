using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs;

namespace Application.Services.Interfaces
{
    public interface ISalesService
    {
        Task<ReceiptDto> CreateSaleAsync(CreateSaleRequest request, string userId,
                                         CancellationToken ct = default);
    }
}
