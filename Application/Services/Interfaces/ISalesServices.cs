using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs;

namespace Application.Services.Interfaces
{
    public interface ISalesServices
    {
        Task<ReceiptDto> CreateSaleAsync(CreateSaleRequest request, string userId,
                                         CancellationToken ct = default);
    }
}
