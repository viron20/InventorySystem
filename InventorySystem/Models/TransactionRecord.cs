namespace InventorySystem.Models
{
    public enum TransactionType
    {
        IN,
        OUT
    }

    public class TransactionRecord
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public string ProductName { get; private set; }
        public TransactionType Type { get; private set; }
        public int Quantity { get; private set; }
        public int StockBefore { get; private set; }
        public int StockAfter { get; private set; }
        public string Notes { get; private set; }
        public DateTime TransactionDate { get; private set; }
        public string PerformedBy { get; private set; }

        private static int _nextId = 1;

        public TransactionRecord(int productId, string productName, TransactionType type,
            int quantity, int stockBefore, int stockAfter, string notes, string performedBy)
        {
            Id = _nextId++;
            ProductId = productId;
            ProductName = productName;
            Type = type;
            Quantity = quantity;
            StockBefore = stockBefore;
            StockAfter = stockAfter;
            Notes = notes;
            TransactionDate = DateTime.Now;
            PerformedBy = performedBy;
        }

        public override string ToString()
        {
            string typeLabel = Type == TransactionType.IN ? "[+IN ]" : "[-OUT]";
            return $"#{Id:D4} {typeLabel} | {TransactionDate:yyyy-MM-dd HH:mm} | " +
                   $"Product: {ProductName} | Qty: {Quantity} | " +
                   $"Stock: {StockBefore} → {StockAfter} | By: {PerformedBy}" +
                   (string.IsNullOrEmpty(Notes) ? "" : $" | Notes: {Notes}");
        }
    }
}
