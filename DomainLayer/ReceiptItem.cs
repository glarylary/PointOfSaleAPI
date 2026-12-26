namespace PointOfSaleAPI.DomainLayer
{
    public class ReceiptItem
    {
       public int Id { get; set; }
        public int ReceiptId { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
        public int Quantity { get; set; }
        public long UnitPrice { get; set; }

    }
}
