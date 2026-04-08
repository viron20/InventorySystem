using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Helpers
{
    public static class DisplayHelper
    {
        // ─────────────────────────────────────────────────────────
        //  PRODUCTS TABLE
        // ─────────────────────────────────────────────────────────
        public static void ShowProductTable(List<Product> products, InventoryService service)
        {
            if (products.Count == 0)
            {
                ConsoleHelper.PrintWarning("No products to display.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            string header = $"  {"ID",-5} {"Name",-22} {"Category",-16} {"Supplier",-18} {"Price",10} {"Qty",6}  {"Value",12}";
            Console.WriteLine(header);
            Console.WriteLine("  " + new string('─', 93));
            Console.ResetColor();

            foreach (var p in products)
            {
                var category = service.GetCategoryById(p.CategoryId);
                var supplier = service.GetSupplierById(p.SupplierId);

                string catName = category?.Name ?? "N/A";
                string supName = supplier?.Name ?? "N/A";

                bool isLow = p.IsLowStock();

                if (isLow) Console.ForegroundColor = ConsoleColor.Red;
                else Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine(
                    $"  {p.Id,-5} {p.Name,-22} {catName,-16} {supName,-18} {p.Price,10:N2} {p.Quantity,6}  {p.TotalValue,12:N2}"
                );
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 93));
            Console.ResetColor();
            ConsoleHelper.PrintInfo($"Total products shown: {products.Count}");
        }

        // ─────────────────────────────────────────────────────────
        //  PRODUCT DETAIL CARD
        // ─────────────────────────────────────────────────────────
        public static void ShowProductDetail(Product p, InventoryService service)
        {
            var category = service.GetCategoryById(p.CategoryId);
            var supplier = service.GetSupplierById(p.SupplierId);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  ┌─ Product Detail ─────────────────────────────┐");
            Console.ResetColor();
            Console.WriteLine($"  │  ID          : {p.Id}");
            Console.WriteLine($"  │  Name        : {p.Name}");
            Console.WriteLine($"  │  Description : {p.Description}");
            Console.WriteLine($"  │  Category    : {category?.Name ?? "N/A"} (ID: {p.CategoryId})");
            Console.WriteLine($"  │  Supplier    : {supplier?.Name ?? "N/A"} (ID: {p.SupplierId})");
            Console.WriteLine($"  │  Price       : ₱{p.Price:N2}");

            if (p.IsLowStock())
                Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine($"  │  Quantity    : {p.Quantity}" + (p.IsLowStock() ? "  ⚠ LOW STOCK" : ""));
            Console.ResetColor();
            Console.WriteLine($"  │  Total Value : ₱{p.TotalValue:N2}");
            Console.WriteLine($"  │  Created     : {p.CreatedAt:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"  │  Updated     : {p.UpdatedAt:yyyy-MM-dd HH:mm}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  └───────────────────────────────────────────────┘");
            Console.ResetColor();
        }

        // ─────────────────────────────────────────────────────────
        //  CATEGORIES TABLE
        // ─────────────────────────────────────────────────────────
        public static void ShowCategoryTable(List<Category> categories)
        {
            if (categories.Count == 0)
            {
                ConsoleHelper.PrintWarning("No categories found.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {"ID",-6} {"Name",-22} {"Description",-40}");
            Console.WriteLine("  " + new string('─', 70));
            Console.ResetColor();

            foreach (var c in categories)
                Console.WriteLine($"  {c.Id,-6} {c.Name,-22} {c.Description,-40}");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 70));
            Console.ResetColor();
        }

        // ─────────────────────────────────────────────────────────
        //  SUPPLIERS TABLE
        // ─────────────────────────────────────────────────────────
        public static void ShowSupplierTable(List<Supplier> suppliers)
        {
            if (suppliers.Count == 0)
            {
                ConsoleHelper.PrintWarning("No suppliers found.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {"ID",-6} {"Name",-22} {"Contact",-20} {"Phone",-15} {"Email",-30}");
            Console.WriteLine("  " + new string('─', 95));
            Console.ResetColor();

            foreach (var s in suppliers)
                Console.WriteLine($"  {s.Id,-6} {s.Name,-22} {s.ContactPerson,-20} {s.Phone,-15} {s.Email,-30}");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 95));
            Console.ResetColor();
        }

        // ─────────────────────────────────────────────────────────
        //  TRANSACTIONS TABLE
        // ─────────────────────────────────────────────────────────
        public static void ShowTransactionTable(List<TransactionRecord> records)
        {
            if (records.Count == 0)
            {
                ConsoleHelper.PrintWarning("No transaction records found.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {"#",-6} {"Type",-6} {"Date",-18} {"Product",-22} {"Qty",5} {"Before",7} {"After",7}  {"By",-15}  Notes");
            Console.WriteLine("  " + new string('─', 100));
            Console.ResetColor();

            foreach (var t in records)
            {
                if (t.Type == TransactionType.IN)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Yellow;

                string type = t.Type == TransactionType.IN ? "+IN" : "-OUT";
                Console.WriteLine(
                    $"  {t.Id,-6} {type,-6} {t.TransactionDate:MM-dd-yyyy HH:mm}  " +
                    $"{t.ProductName,-22} {t.Quantity,5} {t.StockBefore,7} {t.StockAfter,7}  " +
                    $"{t.PerformedBy,-15}  {t.Notes}"
                );
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 100));
            Console.ResetColor();
            ConsoleHelper.PrintInfo($"Total records: {records.Count}");
        }
    }
}
