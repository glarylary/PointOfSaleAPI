using Application.DTOs;
using Application.Interfaces;
using Application.Services.Interfaces;
using PointOfSaleAPI.DomainLayer;
using PointOfSaleAPI.DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.Implementation
{
    public class StockService(IItemRepository items,
                             IStockMovementRepository movements,
                             IGenericRepository<Category> categories,
                             IUnitOfWork unitOfWork) : IStockService
    {
        public async Task<ItemDto> RestockAsync(int itemId, RestockRequest request, string userId,
                                   CancellationToken ct = default)
        {
            if (request.Quantity <= 0)
            {
                throw new BusinessRuleException("Quantity must be greater than zero.");
            }

            var itemToRestock = await items.GetByIdAsync(itemId, ct);
            if (itemToRestock == null)
            {
                throw new BusinessRuleException($"Item with ID {itemId} not found.");
            }

            itemToRestock.Quantity += request.Quantity;

            movements.Add(new StockMovement
            {
                ItemId = itemId,
                QuantityChange = request.Quantity,
                UserId = userId,
                Type = StockMovementType.Restock,
                Timestamp = DateTime.UtcNow
            });

            await unitOfWork.SaveChangesAsync(ct);

            var category = await categories.GetByIdAsync(itemToRestock.CategoryId, ct);

            return await ToDtoAsync(itemToRestock, ct);

        }

        public async Task<ItemDto> CorrectAsync(int itemId, CorrectStockRequest request,
            string userId, CancellationToken ct = default)
        {
            if (request.CountedQuantity < 0)
                throw new BusinessRuleException("Counted quantity cannot be negative.");

            var item = await items.GetByIdAsync(itemId, ct)
                ?? throw new BusinessRuleException($"Item with ID {itemId} not found.");

            var change = request.CountedQuantity - item.Quantity;

            if (change != 0)
            {
                item.Quantity = request.CountedQuantity;
                movements.Add(new StockMovement
                {
                    ItemId = itemId,
                    QuantityChange = change,
                    UserId = userId,
                    Type = StockMovementType.Correction,
                    Timestamp = DateTime.UtcNow
                });
                await unitOfWork.SaveChangesAsync(ct);
            }

            return await ToDtoAsync(item, ct);
        }

        private async Task<ItemDto> ToDtoAsync(Item item, CancellationToken ct)
        {
            var category = await categories.GetByIdAsync(item.CategoryId, ct);

            return new ItemDto(
                item.Id, item.Name, item.Barcode, item.Price, item.Quantity,
                item.IsAvailable, item.Quantity <= item.LowStockThreshold,
                item.CategoryId, category!.Name);
        }

    }
}
