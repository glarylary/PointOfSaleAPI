using System;
using System.Collections.Generic;
using System.Text;

using Application.DTOs;
using Application.Interfaces;
using Application.Services.Interfaces;
using PointOfSaleAPI.DomainLayer;
using PointOfSaleAPI.DomainLayer.Enums;

namespace Application.Services.Implementation
{
    public class SaleService(IItemRepository items,
                             IReceiptRepository receipts,
                             IStockMovementRepository movements,
                             IUnitOfWork unitOfWork) : ISalesServices
    {
        public async Task<ReceiptDto> CreateSaleAsync(CreateSaleRequest request, string userId,
                                         CancellationToken ct = default)
        {
            // if the receipt has no lines or any line has a quantity of 0 or less, throw an exception
            if (request.SaleLines.Count == 0 || request.SaleLines.Any(l => l.Quantity <= 0))
                throw new BusinessRuleException("The sale has no valid lines.");

            // merge repeated items so the stock check sees the correct total
            var realQuantity = request.SaleLines
                .GroupBy(l => l.ItemId)
                .ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));

            // check if any of the items are out of stock
            var found = await items.GetByMultipleIDsAsync(realQuantity.Keys.ToList(), ct);
            if (found.Count != realQuantity.Count)
                throw new BusinessRuleException("Some of the items in the sale do not exist.");

            // building the receipt and initiating stock movements
            var now = DateTime.UtcNow;
            var lines = new List<ReceiptItem>();
            var receipt = new Receipt { UserId = userId, CreatedAt = now, ReceiptItems = lines };

            foreach (var item in found)
            {
                var quantity = realQuantity[item.Id];

                if (!item.IsAvailable)
                    throw new BusinessRuleException($"Item {item.Name} is not available.");

                if (item.Quantity < quantity)
                    throw new BusinessRuleException($"Not enough {item.Name} in stock.");

                item.Quantity -= quantity;

                lines.Add(new ReceiptItem
                {
                    ItemId = item.Id, Item = item,
                    Quantity = quantity,
                    UnitPrice = item.Price
                });

                movements.Add(new StockMovement
                {
                    ItemId = item.Id,
                    QuantityChange = -quantity,
                    Type = StockMovementType.Sale, Timestamp = now,
                    UserId = userId, Receipt = receipt
                });
            }
                // calculating the total price of the receipt
                receipt.TotalAmount = lines.Sum(l => l.UnitPrice * l.Quantity);
                receipts.Add(receipt);

                await unitOfWork.SaveChangesAsync(ct);

                return new ReceiptDto(receipt.Id, receipt.CreatedAt, receipt.UserId,
                    receipt.TotalAmount,
                    lines.Select(l => new ReceiptLineDto
                    (l.ItemId, l.Item.Name, l.Quantity,
                    l.UnitPrice, l.Quantity * l.UnitPrice))
                    .ToList());




        }

    }
}
