namespace PointOfSaleAPI.DomainLayer
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public long Price { get; set; }
        public int Quantity { get; set; } = 0;
        public int LowStockThreshold { get; set; } = 0;
        public bool IsAvailable { get; set; }
        public string Barcode { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
