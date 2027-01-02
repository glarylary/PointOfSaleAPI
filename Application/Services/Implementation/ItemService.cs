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
    public class ItemService(IUnitOfWork unitOfWork, IItemRepository items, IStockMovementRepository movements, IGenericRepository<Category> categories) : IItemService
    {
        public async Task<IReadOnlyList<ItemDto>> GetAllAsync(CancellationToken ct = default)
        {
            var itemList = await items.GetAllWithCategoryAsync(ct);
            return itemList.Select(i => new ItemDto(
                i.Id, 
                i.Name, 
                i.Barcode, 
                i.Price, 
                i.Quantity, 
                i.IsAvailable,
                i.Quantity <= i.LowStockThreshold,
                i.CategoryId, i.Category?.Name ?? string.Empty)).ToList();
        }

        public async Task<ItemDto?> GetByBarcodeAsync(string barcode, CancellationToken ct = default)
        {
            var item = await items.GetItemByBarcodeAsync(barcode, ct);
            return item is null ? null : ToDto(item, item.Category.Name);
        }

        public async Task<ItemDto> CreateAsync(CreateItemRequest request, string userId,
                                               CancellationToken ct = default)
        {
            // 1. check
            if (await items.BarCodeExistsAsync(request.Barcode, ct))
                throw new BusinessRuleException("This barcode already exists.");

            var category = await categories.GetByIdAsync(request.CategoryId, ct)
                ?? throw new BusinessRuleException("Category not found.");

            // 2. build the entity
            var item = new Item
            {
                Name = request.Name,
                Barcode = request.Barcode,
                Price = request.Price,
                Quantity = request.InitialQuantity,
                LowStockThreshold = request.LowStockThreshold,
                CategoryId = category.Id,
                IsAvailable = true
            };

            // 3. add
            items.Add(item);

            if (request.InitialQuantity > 0)
            {
                movements.Add(new StockMovement
                {
                    ItemId = item.Id,
                    QuantityChange = request.InitialQuantity,
                    Type = StockMovementType.Restock,
                    Timestamp = DateTime.UtcNow,
                    UserId = userId
                });
            }

            // 4. save once
            await unitOfWork.SaveChangesAsync(ct);

            // 5. return the DTO
            return ToDto(item, category.Name);
        }

        public async Task<ItemDto> UpdateAsync(int id, UpdateItemRequest request,
                                       CancellationToken ct = default)
        {
            var item = await items.GetByIdAsync(id, ct)
                ?? throw new BusinessRuleException($"Item with ID {id} not found.");

            // only check the barcode if it's changing
            if (item.Barcode != request.Barcode &&
                await items.BarCodeExistsAsync(request.Barcode, ct))
                throw new BusinessRuleException("This barcode already exists.");

            var category = await categories.GetByIdAsync(request.CategoryId, ct)
                ?? throw new BusinessRuleException("Category not found.");

            item.Name = request.Name;
            item.Barcode = request.Barcode;
            item.Price = request.Price;
            item.LowStockThreshold = request.LowStockThreshold;
            item.CategoryId = category.Id;
            item.IsAvailable = request.IsAvailable;

            await unitOfWork.SaveChangesAsync(ct);

            return ToDto(item, category.Name);
        }

        private static ItemDto ToDto(Item item, string categoryName) => new(
            item.Id, item.Name, item.Barcode, item.Price, item.Quantity,
            item.IsAvailable, item.Quantity <= item.LowStockThreshold,
            item.CategoryId, categoryName);
    }


}
