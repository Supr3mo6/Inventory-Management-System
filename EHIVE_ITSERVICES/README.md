# EHIVE ITSERVICES
## INVENTORY MANAGEMENT & STOCK TRACKING SYSTEM

- **Developers:** Jhake Ryan Lunda, John Mark Englesa
- **Stack:** C# (.NET 10 Windows Forms) + MySQL Server / MySQL Workbench (Port 3307)

---

## 🎯 System Overview

This system provides a centralized, relational database system for **EHIVE ITSERVICES** normalized to **Third Normal Form (3NF)**.

### 🔑 Key Modules & Documentation Alignment

| Requirement / Rule | Implementation in C# System |
| :--- | :--- |
| **FR-01: User Authentication** | [`LoginForm.cs`](file:///C:/Users/User/.gemini/antigravity/scratch/ProductInventorySystem/Forms/LoginForm.cs) with SHA-256 (`SHA2(..., 256)`) password verification matching MySQL |
| **FR-02 & BR-09: User Management** | Admin-exclusive "User Accounts" tab allowing adding, editing, and deactivating accounts |
| **FR-03 & BR-01: Item Management** | Full CRUD for items with unique `item_code`, unit, cost, reorder level, and category binding |
| **FR-04: Categories & Suppliers** | Dedicated management for Categories and Suppliers (contact, phone, address, email) |
| **FR-05 & BR-02: Stock-In Transactions** | Receiving from supplier with multi-item line entry, auto-incrementing `quantity_on_hand` via database trigger |
| **FR-06 & BR-03: Stock-Out Transactions** | Issuing items to office/person with multi-item line entry, auto-decrementing `quantity_on_hand` |
| **FR-07 & FR-08: Stock Verification** | Real-time frontend check and database trigger rejection (`SIGNAL SQLSTATE '45000'`) if requested qty exceeds stock on hand |
| **FR-09 & BR-06: Inventory Monitoring** | Real-time query of view [`v_inventory_status`](file:///C:/Users/User/.gemini/antigravity/scratch/ProductInventorySystem/schema.sql) with status badges (`In Stock`, `Low Stock`, `Out of Stock`) |
| **FR-10: Low Stock Alerts** | Automatic filtering of items at or below their reorder level |
| **FR-11 & FR-12: Audit & History** | Stock-In and Stock-Out transaction logs showing exact user, date, reference no, and items |
| **BR-08: Data Integrity** | Soft deactivation (`status = 'Inactive'`) instead of deletion to preserve historical transactions |

---

## 🗄️ Database Architecture (`inventory_db`)

The database consists of **8 relational tables**, **3 triggers**, and **1 monitoring view**:

1. `users` — `user_id`, `full_name`, `username`, `password_hash`, `role` (Admin/Staff), `status` (Active/Inactive)
2. `categories` — `category_id`, `category_name`, `description`
3. `suppliers` — `supplier_id`, `supplier_name`, `contact_person`, `phone`, `email`, `address`
4. `items` — `item_id`, `item_code`, `item_name`, `category_id`, `unit`, `unit_cost`, `reorder_level`, `quantity_on_hand`, `status`
5. `stock_in` — `stock_in_id`, `reference_no`, `supplier_id`, `received_by`, `date_received`, `remarks`
6. `stock_in_items` — `stock_in_item_id`, `stock_in_id`, `item_id`, `quantity`, `unit_cost`
7. `stock_out` — `stock_out_id`, `reference_no`, `issued_to`, `purpose`, `issued_by`, `date_issued`, `remarks`
8. `stock_out_items` — `stock_out_item_id`, `stock_out_id`, `item_id`, `quantity`

### Triggers & View
- `trg_stock_in_after_insert`: Automatically increases `items.quantity_on_hand` when items are received.
- `trg_stock_out_before_insert`: Enforces `BR-05` by blocking issuance if `quantity > quantity_on_hand`.
- `trg_stock_out_after_insert`: Automatically decreases `items.quantity_on_hand` when items are issued.
- `v_inventory_status`: Pre-computed view for item code, name, category, unit, stock, reorder level, and status badge.

---

## 👥 Default User Accounts

| Username | Password | Role | Description |
| :--- | :--- | :--- | :--- |
| `admin` | `admin123` | **Admin** | Full access including User Account management |
| `jdelacruz` | `staff123` | **Staff** | Inventory clerk (can record stock-in/stock-out and add items) |
| `areyes` | `staff456` | **Staff** | Inventory clerk |

---

## ⚙️ MySQL Connection Settings (`dbsettings.json`)

The database connection parameters are stored in [`dbsettings.json`](file:///C:/Users/User/.gemini/antigravity/scratch/ProductInventorySystem/dbsettings.json):
```json
{
  "Server": "localhost",
  "Port": 3307,
  "Database": "inventory_db",
  "UserId": "root",
  "Password": "YOUR_MYSQL_PASSWORD_HERE"
}
```
You can type your MySQL password directly into [`dbsettings.json`](file:///C:/Users/User/.gemini/antigravity/scratch/ProductInventorySystem/dbsettings.json) or configure it through the **DB Settings** button on the Login screen.

---

## 🚀 Running the Project

### 1. Ensure MySQL Server is Running
1. Open **MySQL Workbench**.
2. Connect to your local instance on port `3307` to confirm the server is running.
3. *(Optional)* You can open and execute [`schema.sql`](file:///C:/Users/User/.gemini/antigravity/scratch/ProductInventorySystem/schema.sql) in MySQL Workbench, or let the C# app create it automatically!

### 2. Run the Application
Open a terminal in the project directory:
```powershell
cd C:\Users\User\.gemini\antigravity\scratch\ProductInventorySystem
dotnet run
```
*Alternatively, open `ProductInventorySystem.csproj` in **Visual Studio** or **VS Code** and press **F5**.*

> [!NOTE]
> On the first login screen, click **DB Settings**, enter your MySQL root password, and click **Test Connection** -> **Save & Apply**. The application will automatically create the database `inventory_db`, triggers, and sample data.
