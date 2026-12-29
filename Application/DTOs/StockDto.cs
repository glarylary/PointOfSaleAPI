using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs
{
    public record RestockRequest([Range(1, int.MaxValue)] int Quantity);
    public record CorrectStockRequest([Range(0, int.MaxValue)] int CountedQuantity);
    public record StockMovementDto(
        int Id, int ItemId, int QuantityChange, string Type,
        DateTime Timestamp, string UserId);
}
