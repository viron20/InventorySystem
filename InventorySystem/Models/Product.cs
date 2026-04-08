namespace InventorySystem.Models
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; set; }

        private static int _nextId = 1;

        public Product(string name, string description, decimal price, int quantity, int categoryId, int supplierId)
        {
            Id = _nextId++;
            Name = name;
            Description = description;
            Price = price;
            Quantity = quantity;
            CategoryId = categoryId;
            SupplierId = supplierId;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        public decimal TotalValue => Price * Quantity;

        public bool IsLowStock(int threshold = 5) => Quantity < threshold;
    }
}
