namespace PointOfSaleAPI.DomainLayer
{
    public class Receipt
    {
        public int Id { get; set; }
        public string UserId { get; set; } // the cashier who created the receipt
        public DateTime CreatedAt { get; set; }
        public long TotalAmount { get; set; }
        public IReadOnlyCollection<ReceiptItem> ReceiptItems { get; set; }
    }
}
