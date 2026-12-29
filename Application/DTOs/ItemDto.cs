using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public record ItemDto(
    int Id, string Name, string Barcode, long Price, int Quantity,
    bool IsAvailable, bool IsLowStock, int CategoryId, string CategoryName);

public record CreateItemRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(50)] string Barcode,
    [Range(1, int.MaxValue)] long Price,
    [Range(0, int.MaxValue)] int InitialQuantity,
    [Range(0, int.MaxValue)] int LowStockThreshold,
    int CategoryId);

public record UpdateItemRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(50)] string Barcode,
    [Range(1, int.MaxValue)] long Price,
    [Range(0, int.MaxValue)] int LowStockThreshold,
    int CategoryId,
    bool IsAvailable);
