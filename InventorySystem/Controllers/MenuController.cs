using InventorySystem.Helpers;
using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Controllers
{
    public class MenuController
    {
        private readonly InventoryService _service;

        public MenuController(InventoryService service)
        {
            _service = service;
        }

        // ─────────────────────────────────────────────────────────
        //  MAIN MENU
        // ─────────────────────────────────────────────────────────
        public void Run()
        {
            while (true)
            {
                ShowMainMenu();
                int choice = ConsoleHelper.PromptInt("Enter choice", 0, 13);

                try
                {
                    switch (choice)
                    {
                        case 1:  AddCategory();         break;
                        case 2:  AddSupplier();         break;
                        case 3:  AddProduct();          break;
                        case 4:  ViewProducts();        break;
                        case 5:  SearchProduct();       break;
                        case 6:  UpdateProduct();       break;
                        case 7:  DeleteProduct();       break;
                        case 8:  RestockProduct();      break;
                        case 9:  DeductStock();         break;
                        case 10: ViewTransactions();    break;
                        case 11: LowStockItems();       break;
                        case 12: TotalInventoryValue(); break;
                        case 13: ViewCategoriesAndSuppliers(); break;
                        case 0:
                            Console.WriteLine();
                            ConsoleHelper.PrintInfo("Thank you for using the Inventory System. Goodbye!");
                            Console.WriteLine();
                            return;
                    }
                }
                catch (KeyNotFoundException ex)
                {
                    ConsoleHelper.PrintError(ex.Message);
                }
                catch (ArgumentException ex)
                {
                    ConsoleHelper.PrintError(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    ConsoleHelper.PrintError(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleHelper.PrintError($"Unexpected error: {ex.Message}");
                }

                ConsoleHelper.PauseForUser();
            }
        }

        private void ShowMainMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════════╗");
            Console.WriteLine("  ║         CLI INVENTORY MANAGEMENT SYSTEM      ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  Logged in as: {_service.CurrentUser.FullName} ({_service.CurrentUser.Role}) " +
                              $"| {DateTime.Now:MMM dd, yyyy HH:mm}");
            Console.ResetColor();

            ConsoleHelper.PrintDivider();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  📦 INVENTORY SETUP");
            Console.ResetColor();
            Console.WriteLine("     1.  Add Category");
            Console.WriteLine("     2.  Add Supplier");
            Console.WriteLine("     3.  Add Product");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  🔍 PRODUCT MANAGEMENT");
            Console.ResetColor();
            Console.WriteLine("     4.  View All Products");
            Console.WriteLine("     5.  Search Product");
            Console.WriteLine("     6.  Update Product");
            Console.WriteLine("     7.  Delete Product");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  📊 STOCK MANAGEMENT");
            Console.ResetColor();
            Console.WriteLine("     8.  Restock Product");
            Console.WriteLine("     9.  Deduct Stock");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  🧾 TRANSACTIONS");
            Console.ResetColor();
            Console.WriteLine("     10. View Transaction History");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ⚠️  INVENTORY INSIGHTS");
            Console.ResetColor();
            Console.WriteLine("     11. Low Stock Items");
            Console.WriteLine("     12. Total Inventory Value");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  📋 REFERENCE");
            Console.ResetColor();
            Console.WriteLine("     13. View Categories & Suppliers");

            ConsoleHelper.PrintDivider();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("     0.  Exit");
            Console.ResetColor();
            ConsoleHelper.PrintDivider();
        }

        // ─────────────────────────────────────────────────────────
        //  1. ADD CATEGORY
        // ─────────────────────────────────────────────────────────
        private void AddCategory()
        {
            ConsoleHelper.PrintHeader("Add New Category");

            string name = ConsoleHelper.PromptString("Category Name");
            string desc = ConsoleHelper.PromptString("Description", allowEmpty: true);

            _service.AddCategory(name, desc);
            ConsoleHelper.PrintSuccess($"Category '{name}' added successfully.");
        }

        // ─────────────────────────────────────────────────────────
        //  2. ADD SUPPLIER
        // ─────────────────────────────────────────────────────────
        private void AddSupplier()
        {
            ConsoleHelper.PrintHeader("Add New Supplier");

            string name    = ConsoleHelper.PromptString("Supplier Name");
            string contact = ConsoleHelper.PromptString("Contact Person");
            string phone   = ConsoleHelper.PromptString("Phone Number");
            string email   = ConsoleHelper.PromptString("Email", allowEmpty: true);

            _service.AddSupplier(name, contact, phone, email);
            ConsoleHelper.PrintSuccess($"Supplier '{name}' added successfully.");
        }

        // ─────────────────────────────────────────────────────────
        //  3. ADD PRODUCT
        // ─────────────────────────────────────────────────────────
        private void AddProduct()
        {
            ConsoleHelper.PrintHeader("Add New Product");

            ConsoleHelper.PrintSectionTitle("Available Categories");
            DisplayHelper.ShowCategoryTable(_service.GetAllCategories());

            ConsoleHelper.PrintSectionTitle("Available Suppliers");
            DisplayHelper.ShowSupplierTable(_service.GetAllSuppliers());

            Console.WriteLine();
            string name  = ConsoleHelper.PromptString("Product Name");
            string desc  = ConsoleHelper.PromptString("Description", allowEmpty: true);
            decimal price = ConsoleHelper.PromptDecimal("Price (₱)", min: 0);
            int qty      = ConsoleHelper.PromptInt("Initial Quantity", min: 0);
            int catId    = ConsoleHelper.PromptInt("Category ID", min: 1);
            int supId    = ConsoleHelper.PromptInt("Supplier ID", min: 1);

            _service.AddProduct(name, desc, price, qty, catId, supId);
            ConsoleHelper.PrintSuccess($"Product '{name}' added successfully.");
        }

        // ─────────────────────────────────────────────────────────
        //  4. VIEW ALL PRODUCTS
        // ─────────────────────────────────────────────────────────
        private void ViewProducts()
        {
            ConsoleHelper.PrintHeader("All Products");
            ConsoleHelper.PrintInfo("Red rows indicate low stock (quantity < 5)");
            DisplayHelper.ShowProductTable(_service.GetAllProducts(), _service);
        }

        // ─────────────────────────────────────────────────────────
        //  5. SEARCH PRODUCT
        // ─────────────────────────────────────────────────────────
        private void SearchProduct()
        {
            ConsoleHelper.PrintHeader("Search Product");

            string keyword = ConsoleHelper.PromptString("Enter product name or ID");
            var results = _service.SearchProducts(keyword);

            if (results.Count == 0)
            {
                ConsoleHelper.PrintWarning($"No products found matching '{keyword}'.");
                return;
            }

            ConsoleHelper.PrintSuccess($"Found {results.Count} result(s):");

            if (results.Count == 1)
                DisplayHelper.ShowProductDetail(results[0], _service);
            else
                DisplayHelper.ShowProductTable(results, _service);
        }

        // ─────────────────────────────────────────────────────────
        //  6. UPDATE PRODUCT
        // ─────────────────────────────────────────────────────────
        private void UpdateProduct()
        {
            ConsoleHelper.PrintHeader("Update Product");

            int id = ConsoleHelper.PromptInt("Enter Product ID to update", min: 1);
            var product = _service.GetProductById(id)
                ?? throw new KeyNotFoundException($"Product with ID {id} not found.");

            DisplayHelper.ShowProductDetail(product, _service);
            Console.WriteLine();
            ConsoleHelper.PrintInfo("Leave blank to keep current value.");

            string name  = ConsoleHelper.PromptOptionalString("Name", product.Name);
            string desc  = ConsoleHelper.PromptOptionalString("Description", product.Description);

            Console.Write($"  Price (₱) [{product.Price:N2}] (press Enter to keep): ");
            string? priceInput = Console.ReadLine()?.Trim();
            decimal? price = string.IsNullOrWhiteSpace(priceInput) ? null :
                (decimal.TryParse(priceInput, out decimal p) ? p : throw new ArgumentException("Invalid price value."));

            ConsoleHelper.PrintSectionTitle("Available Categories");
            DisplayHelper.ShowCategoryTable(_service.GetAllCategories());
            Console.Write($"  Category ID [{product.CategoryId}] (press Enter to keep): ");
            string? catInput = Console.ReadLine()?.Trim();
            int? catId = string.IsNullOrWhiteSpace(catInput) ? null :
                (int.TryParse(catInput, out int c) ? c : throw new ArgumentException("Invalid Category ID."));

            ConsoleHelper.PrintSectionTitle("Available Suppliers");
            DisplayHelper.ShowSupplierTable(_service.GetAllSuppliers());
            Console.Write($"  Supplier ID [{product.SupplierId}] (press Enter to keep): ");
            string? supInput = Console.ReadLine()?.Trim();
            int? supId = string.IsNullOrWhiteSpace(supInput) ? null :
                (int.TryParse(supInput, out int s) ? s : throw new ArgumentException("Invalid Supplier ID."));

            _service.UpdateProduct(id, name, desc, price, catId, supId);
            ConsoleHelper.PrintSuccess($"Product ID {id} updated successfully.");
        }

        // ─────────────────────────────────────────────────────────
        //  7. DELETE PRODUCT
        // ─────────────────────────────────────────────────────────
        private void DeleteProduct()
        {
            ConsoleHelper.PrintHeader("Delete Product");

            int id = ConsoleHelper.PromptInt("Enter Product ID to delete", min: 1);
            var product = _service.GetProductById(id)
                ?? throw new KeyNotFoundException($"Product with ID {id} not found.");

            DisplayHelper.ShowProductDetail(product, _service);
            Console.WriteLine();

            if (!ConsoleHelper.Confirm($"Are you sure you want to delete '{product.Name}'?"))
            {
                ConsoleHelper.PrintInfo("Delete cancelled.");
                return;
            }

            _service.DeleteProduct(id);
            ConsoleHelper.PrintSuccess($"Product '{product.Name}' deleted successfully.");
        }

        // ─────────────────────────────────────────────────────────
        //  8. RESTOCK PRODUCT
        // ─────────────────────────────────────────────────────────
        private void RestockProduct()
        {
            ConsoleHelper.PrintHeader("Restock Product");

            DisplayHelper.ShowProductTable(_service.GetAllProducts(), _service);
            Console.WriteLine();

            int id = ConsoleHelper.PromptInt("Enter Product ID to restock", min: 1);
            var product = _service.GetProductById(id)
                ?? throw new KeyNotFoundException($"Product with ID {id} not found.");

            ConsoleHelper.PrintInfo($"Current stock for '{product.Name}': {product.Quantity}");
            int qty = ConsoleHelper.PromptInt("Quantity to add", min: 1);
            string notes = ConsoleHelper.PromptString("Notes / Reference", allowEmpty: true);

            _service.RestockProduct(id, qty, notes);
            ConsoleHelper.PrintSuccess($"Restocked '{product.Name}' by {qty}. New stock: {product.Quantity}");
        }

        // ─────────────────────────────────────────────────────────
        //  9. DEDUCT STOCK
        // ─────────────────────────────────────────────────────────
        private void DeductStock()
        {
            ConsoleHelper.PrintHeader("Deduct Stock");

            DisplayHelper.ShowProductTable(_service.GetAllProducts(), _service);
            Console.WriteLine();

            int id = ConsoleHelper.PromptInt("Enter Product ID to deduct from", min: 1);
            var product = _service.GetProductById(id)
                ?? throw new KeyNotFoundException($"Product with ID {id} not found.");

            ConsoleHelper.PrintInfo($"Current stock for '{product.Name}': {product.Quantity}");
            int qty = ConsoleHelper.PromptInt("Quantity to deduct", min: 1);
            string notes = ConsoleHelper.PromptString("Notes / Reference", allowEmpty: true);

            _service.DeductStock(id, qty, notes);
            ConsoleHelper.PrintSuccess($"Deducted {qty} from '{product.Name}'. Remaining stock: {product.Quantity}");
        }

        // ─────────────────────────────────────────────────────────
        //  10. VIEW TRANSACTIONS
        // ─────────────────────────────────────────────────────────
        private void ViewTransactions()
        {
            ConsoleHelper.PrintHeader("Transaction History");

            var transactions = _service.GetAllTransactions();

            if (transactions.Count == 0)
            {
                ConsoleHelper.PrintWarning("No transactions recorded yet.");
                return;
            }

            ConsoleHelper.PrintInfo("Green = Stock IN | Yellow = Stock OUT");
            Console.WriteLine();
            DisplayHelper.ShowTransactionTable(transactions);
        }

        // ─────────────────────────────────────────────────────────
        //  11. LOW STOCK ITEMS
        // ─────────────────────────────────────────────────────────
        private void LowStockItems()
        {
            ConsoleHelper.PrintHeader("Low Stock Items");

            int threshold = ConsoleHelper.PromptInt("Low stock threshold", min: 1, max: 1000);
            var lowStockItems = _service.GetLowStockItems(threshold);

            if (lowStockItems.Count == 0)
            {
                ConsoleHelper.PrintSuccess($"All products have sufficient stock (above {threshold} units).");
                return;
            }

            ConsoleHelper.PrintWarning($"Found {lowStockItems.Count} item(s) below threshold of {threshold}:");
            Console.WriteLine();
            DisplayHelper.ShowProductTable(lowStockItems, _service);
        }

        // ─────────────────────────────────────────────────────────
        //  12. TOTAL INVENTORY VALUE
        // ─────────────────────────────────────────────────────────
        private void TotalInventoryValue()
        {
            ConsoleHelper.PrintHeader("Inventory Value Summary");

            var products = _service.GetAllProducts();
            DisplayHelper.ShowProductTable(products, _service);

            decimal total = _service.GetTotalInventoryValue();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  {'─',70}");
            Console.WriteLine($"  {"TOTAL INVENTORY VALUE",-40} ₱{total,16:N2}");
            Console.WriteLine($"  {'─',70}");
            Console.ResetColor();
        }

        // ─────────────────────────────────────────────────────────
        //  13. VIEW CATEGORIES & SUPPLIERS
        // ─────────────────────────────────────────────────────────
        private void ViewCategoriesAndSuppliers()
        {
            ConsoleHelper.PrintHeader("Categories & Suppliers");

            ConsoleHelper.PrintSectionTitle("Categories");
            DisplayHelper.ShowCategoryTable(_service.GetAllCategories());

            Console.WriteLine();
            ConsoleHelper.PrintSectionTitle("Suppliers");
            DisplayHelper.ShowSupplierTable(_service.GetAllSuppliers());
        }
    }
}
