using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class InventoryService
    {
        private readonly List<Product> _products = new();
        private readonly List<Category> _categories = new();
        private readonly List<Supplier> _suppliers = new();
        private readonly List<TransactionRecord> _transactions = new();

        private User _currentUser;

        public InventoryService(User currentUser)
        {
            _currentUser = currentUser;
            SeedData();
        }

        // ─────────────────────────────────────────────────────────
        //  SEED DATA
        // ─────────────────────────────────────────────────────────
        private void SeedData()
        {
            var cat1 = new Category("Electronics", "Electronic devices and accessories");
            var cat2 = new Category("Office Supplies", "Stationery and office materials");
            var cat3 = new Category("Peripherals", "Computer peripherals and input devices");
            _categories.AddRange(new[] { cat1, cat2, cat3 });

            var sup1 = new Supplier("TechDistrib Inc.", "Maria Santos", "09171234567", "maria@techdistrib.com");
            var sup2 = new Supplier("OfficeWorld PH", "Juan Reyes", "09281234567", "juan@officeworld.ph");
            _suppliers.AddRange(new[] { sup1, sup2 });

            _products.Add(new Product("Wireless Mouse", "Ergonomic 2.4GHz mouse", 499.00m, 30, cat1.Id, sup1.Id));
            _products.Add(new Product("USB-C Hub", "7-in-1 multiport adapter", 1299.00m, 3, cat1.Id, sup1.Id));
            _products.Add(new Product("Ballpen Box", "Black ink, 12pcs per box", 85.00m, 50, cat2.Id, sup2.Id));
            _products.Add(new Product("Mechanical Keyboard", "TKL 87-key, brown switch", 2450.00m, 2, cat3.Id, sup1.Id));
            _products.Add(new Product("A4 Bond Paper", "80gsm, 500 sheets/ream", 230.00m, 1, cat2.Id, sup2.Id));
        }

        // ─────────────────────────────────────────────────────────
        //  CATEGORIES
        // ─────────────────────────────────────────────────────────
        public void AddCategory(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");

            if (_categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Category '{name}' already exists.");

            _categories.Add(new Category(name, description));
        }

        public List<Category> GetAllCategories() => _categories;

        public Category? GetCategoryById(int id) => _categories.FirstOrDefault(c => c.Id == id);

        // ─────────────────────────────────────────────────────────
        //  SUPPLIERS
        // ─────────────────────────────────────────────────────────
        public void AddSupplier(string name, string contactPerson, string phone, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Supplier name cannot be empty.");
            if (string.IsNullOrWhiteSpace(contactPerson))
                throw new ArgumentException("Contact person cannot be empty.");
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone number cannot be empty.");

            _suppliers.Add(new Supplier(name, contactPerson, phone, email));
        }

        public List<Supplier> GetAllSuppliers() => _suppliers;

        public Supplier? GetSupplierById(int id) => _suppliers.FirstOrDefault(s => s.Id == id);

        // ─────────────────────────────────────────────────────────
        //  PRODUCTS
        // ─────────────────────────────────────────────────────────
        public void AddProduct(string name, string description, decimal price, int quantity, int categoryId, int supplierId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");
            if (quantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");
            if (GetCategoryById(categoryId) == null)
                throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null)
                throw new ArgumentException($"Supplier ID {supplierId} does not exist.");

            _products.Add(new Product(name, description, price, quantity, categoryId, supplierId));
        }

        public List<Product> GetAllProducts() => _products;

        public Product? GetProductById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public List<Product> SearchProducts(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ArgumentException("Search keyword cannot be empty.");

            keyword = keyword.Trim().ToLower();

            if (int.TryParse(keyword, out int id))
            {
                var byId = GetProductById(id);
                return byId != null ? new List<Product> { byId } : new List<Product>();
            }

            return _products
                .Where(p => p.Name.ToLower().Contains(keyword) ||
                            p.Description.ToLower().Contains(keyword))
                .ToList();
        }

        public void UpdateProduct(int id, string? name, string? description, decimal? price, int? categoryId, int? supplierId)
        {
            var product = GetProductById(id)
                ?? throw new KeyNotFoundException($"Product with ID {id} not found.");

            if (!string.IsNullOrWhiteSpace(name)) product.Name = name;
            if (!string.IsNullOrWhiteSpace(description)) product.Description = description;

            if (price.HasValue)
            {
                if (price.Value < 0) throw new ArgumentException("Price cannot be negative.");
                product.Price = price.Value;
            }

            if (categoryId.HasValue)
            {
                if (GetCategoryById(categoryId.Value) == null)
                    throw new ArgumentException($"Category ID {categoryId.Value} does not exist.");
                product.CategoryId = categoryId.Value;
            }

            if (supplierId.HasValue)
            {
                if (GetSupplierById(supplierId.Value) == null)
                    throw new ArgumentException($"Supplier ID {supplierId.Value} does not exist.");
                product.SupplierId = supplierId.Value;
            }

            product.UpdatedAt = DateTime.Now;
        }

        public void DeleteProduct(int id)
        {
            var product = GetProductById(id)
                ?? throw new KeyNotFoundException($"Product with ID {id} not found.");

            _products.Remove(product);
        }

        // ─────────────────────────────────────────────────────────
        //  STOCK MANAGEMENT
        // ─────────────────────────────────────────────────────────
        public void RestockProduct(int productId, int quantity, string notes)
        {
            if (quantity <= 0)
                throw new ArgumentException("Restock quantity must be greater than zero.");

            var product = GetProductById(productId)
                ?? throw new KeyNotFoundException($"Product with ID {productId} not found.");

            int before = product.Quantity;
            product.Quantity += quantity;
            product.UpdatedAt = DateTime.Now;

            _transactions.Add(new TransactionRecord(
                product.Id, product.Name, TransactionType.IN,
                quantity, before, product.Quantity, notes, _currentUser.Username));
        }

        public void DeductStock(int productId, int quantity, string notes)
        {
            if (quantity <= 0)
                throw new ArgumentException("Deduction quantity must be greater than zero.");

            var product = GetProductById(productId)
                ?? throw new KeyNotFoundException($"Product with ID {productId} not found.");

            if (product.Quantity < quantity)
                throw new InvalidOperationException(
                    $"Insufficient stock. Available: {product.Quantity}, Requested: {quantity}");

            int before = product.Quantity;
            product.Quantity -= quantity;
            product.UpdatedAt = DateTime.Now;

            _transactions.Add(new TransactionRecord(
                product.Id, product.Name, TransactionType.OUT,
                quantity, before, product.Quantity, notes, _currentUser.Username));
        }

        // ─────────────────────────────────────────────────────────
        //  TRANSACTIONS
        // ─────────────────────────────────────────────────────────
        public List<TransactionRecord> GetAllTransactions() => _transactions;

        public List<TransactionRecord> GetTransactionsByProduct(int productId) =>
            _transactions.Where(t => t.ProductId == productId).ToList();

        // ─────────────────────────────────────────────────────────
        //  INSIGHTS
        // ─────────────────────────────────────────────────────────
        public List<Product> GetLowStockItems(int threshold = 5) =>
            _products.Where(p => p.IsLowStock(threshold)).ToList();

        public decimal GetTotalInventoryValue() =>
            _products.Sum(p => p.TotalValue);

        // ─────────────────────────────────────────────────────────
        //  CURRENT USER
        // ─────────────────────────────────────────────────────────
        public User CurrentUser => _currentUser;
    }
}
