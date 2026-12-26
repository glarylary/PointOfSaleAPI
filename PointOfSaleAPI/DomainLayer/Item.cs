namespace PointOfSaleAPI.DomainLayer
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 0;
        public bool inStock { get; set; }
        public int barcode { get; set; }
        public Category Category { get; set; }
    }
}
