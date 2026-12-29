using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs
{
    public record SaleLineRequest(int ItemId, [Range(1, 1000)] int Quantity);
    public record CreateSaleRequest([Required] List<SaleLineRequest> SaleLines);
    public record ReceiptLineDto(
    int ItemId, string ItemName, int Quantity, long UnitPrice, long LineTotal);

    public record ReceiptDto(
        int Id, DateTime CreatedAt, string UserId, long TotalAmount,
        List<ReceiptLineDto> Lines);
}
