# CLI Inventory Management System (C#)

A console-based inventory management system built with C# and .NET 8, implementing Object-Oriented Programming principles.

---

## Project Structure

```
InventorySystem/
├── Models/
│   ├── Category.cs
│   ├── Supplier.cs
│   ├── Product.cs
│   ├── User.cs
│   └── TransactionRecord.cs
├── Services/
│   └── InventoryService.cs
├── Controllers/
│   └── MenuController.cs
├── Helpers/
│   ├── ConsoleHelper.cs
│   └── DisplayHelper.cs
├── Program.cs
└── InventorySystem.csproj
```

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

---

## How to Run

```bash
# Clone / navigate to project folder
cd InventorySystem

# Build and run
dotnet run
```

---

## Features

| # | Feature | Description |
|---|---------|-------------|
| 1 | Add Category | Register a new product category |
| 2 | Add Supplier | Register a new supplier with contact details |
| 3 | Add Product | Add a new product tied to a category and supplier |
| 4 | View Products | Display all products in a formatted table |
| 5 | Search Product | Search by product name or ID |
| 6 | Update Product | Edit name, description, price, category, supplier |
| 7 | Delete Product | Remove a product (with confirmation prompt) |
| 8 | Restock Product | Increase quantity and log transaction |
| 9 | Deduct Stock | Decrease quantity with negative-stock prevention |
| 10 | View Transactions | Full history of IN/OUT stock movements |
| 11 | Low Stock Items | Filter products below a quantity threshold |
| 12 | Total Inventory Value | Sum of (price × quantity) across all products |
| 13 | View Categories & Suppliers | Reference list for setup |

---

## OOP Concepts Applied

- **Encapsulation** — All models use properties with appropriate access modifiers (`private set`, `public get`)
- **Abstraction** — Business logic isolated in `InventoryService`; UI logic in `MenuController`
- **Static ID generation** — Auto-incrementing IDs per class using `private static int _nextId`
- **Enumerations** — `UserRole` and `TransactionType` for type-safe states
- **Separation of Concerns** — Models, Services, Controllers, Helpers in separate layers

---

## Data Storage

All data is stored **in-memory** using:
- `List<Product>` — product catalog
- `List<Category>` — product categories
- `List<Supplier>` — supplier registry
- `List<TransactionRecord>` — stock movement history

Pre-seeded sample data loads on startup for immediate testing.

---

## Input Validation & Error Handling

- All user input is validated for empty strings, negative numbers, and out-of-range values
- Non-existing IDs throw `KeyNotFoundException` with descriptive messages
- Business rule violations (e.g., negative stock) throw `InvalidOperationException`
- All exceptions are caught at the menu loop level and displayed cleanly

---

## Sample Menu

```
╔══════════════════════════════════════════════╗
║         CLI INVENTORY MANAGEMENT SYSTEM      ║
╚══════════════════════════════════════════════╝
Logged in as: Juan Dela Cruz (Admin) | Apr 07, 2026 10:30

  📦 INVENTORY SETUP
     1.  Add Category
     2.  Add Supplier
     3.  Add Product

  🔍 PRODUCT MANAGEMENT
     4.  View All Products
     5.  Search Product
     6.  Update Product
     7.  Delete Product

  📊 STOCK MANAGEMENT
     8.  Restock Product
     9.  Deduct Stock

  🧾 TRANSACTIONS
     10. View Transaction History

  ⚠️  INVENTORY INSIGHTS
     11. Low Stock Items
     12. Total Inventory Value

  📋 REFERENCE
     13. View Categories & Suppliers
     ─────────────────────────────────────────────
     0.  Exit
```
