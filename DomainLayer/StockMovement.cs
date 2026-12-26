using PointOfSaleAPI.DomainLayer.Enums;

namespace PointOfSaleAPI.DomainLayer
{
    public class StockMovement
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int QuantityChange { get; set; }
        public StockMovementType Type { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserId { get; set; } // the user who performed the stock movement
        public Receipt? Receipt { get; set; } // optional, only for sales
        public int? ReceiptID { get; set; } // optional, only for sales

        private StockMovement() { } // For EF Core
    }
}
