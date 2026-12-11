using System.Globalization;
using System.Text;
using MySqlConnector;

namespace ProductInventorySystem.Data;

/// <summary>
/// Provides Chapter 1 - 6 SQL scripts, application queries, and live database INSERT dumps
/// for viewing and exporting directly from the Dashboard top bar.
/// </summary>
public static class SqlScriptProvider
{
    public static readonly (string Name, string Description)[] Sections =
    {
        ("All Chapters (1 – 6) Complete SQL & Live DB INSERTs", "Complete Chapter 1–6 SQL reference plus live INSERT statements for all rows currently inside inventory_db."),
        ("Live Database INSERTs (Current Rows in inventory_db)", "Reads the live database and generates INSERT INTO statements for every row currently saved in all 9 tables."),
        ("Chapter 1 – 2: System Scope, Business Rules & Entities", "Entity overview and verification queries mapped to Chapters 1 and 2 functional requirements & business rules."),
        ("Chapter 3: Initial Schema, Core Triggers & Sample INSERTs", "CREATE DATABASE, 8 core InnoDB tables, 3 stock triggers, v_inventory_status view, and Chapter 3 INSERT statements."),
        ("Chapter 4: CRUD Queries, JOINs, Subqueries, Aggregates & Views", "Application INSERT/SELECT/UPDATE/DELETE queries plus JOIN, Subquery, Aggregate, and SQL View queries."),
        ("Chapter 5: Transactions, Triggers, Procedures, Functions & Indexes", "START TRANSACTION/COMMIT/ROLLBACK, 3 procedures, 2 functions, audit log + 7 triggers, 4 indexes, and SQLi checks."),
        ("Chapter 6: Roles, Backup, Test Cases (TC-01–TC-23) & Reconciliation", "ims_admin/ims_staff/ims_report roles, mysqldump commands, checksums, stock reconciliation, and orphan checks.")
    };

    public static string GetSqlForSection(int sectionIndex, string? activeReportTitle = null, string? activeReportSql = null)
    {
        return sectionIndex switch
        {
            1 => GetLiveDatabaseInsertsSql(),
            2 => GetChapter1And2Sql(),
            3 => GetChapter3Sql(),
            4 => GetChapter4Sql(activeReportTitle, activeReportSql),
            5 => GetChapter5Sql(),
            6 => GetChapter6Sql(),
            _ => GetAllChapters1To6CombinedSql(activeReportTitle, activeReportSql)
        };
    }

    private static string GetAllChapters1To6CombinedSql(string? activeReportTitle, string? activeReportSql)
    {
        var sb = new StringBuilder();
        sb.AppendLine("-- ============================================================================");
        sb.AppendLine("-- EHIVE IT SERVICES — INVENTORY MANAGEMENT SYSTEM");
        sb.AppendLine("-- COMPLETE CHAPTER 1 - 6 SQL & LIVE DATABASE INSERT EXPORT");
        sb.AppendLine($"-- Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss} | Database: {DatabaseConfig.Database} (Port {DatabaseConfig.Port})");
        sb.AppendLine("-- ============================================================================");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(activeReportSql))
        {
            sb.AppendLine($"-- Currently Selected Report Query: {activeReportTitle}");
            sb.AppendLine($"{activeReportSql.TrimEnd(';')};");
            sb.AppendLine();
        }

        sb.AppendLine("-- ============================================================================");
        sb.AppendLine("-- CHAPTER 1 & 2: SYSTEM SCOPE, BUSINESS RULES & ENTITIES");
        sb.AppendLine("-- ============================================================================");
        sb.AppendLine(GetChapter1And2Sql());
        sb.AppendLine();

        sb.AppendLine("-- ============================================================================");
        sb.AppendLine("-- CHAPTER 3: INITIAL SCHEMA, CORE TRIGGERS & SAMPLE INSERTS");
        sb.AppendLine("-- ============================================================================");
        sb.AppendLine(GetChapter3Sql());
        sb.AppendLine();

        sb.AppendLine("-- ============================================================================");
        sb.AppendLine("-- CHAPTER 4: CRUD OPERATIONS, JOINS, SUBQUERIES, AGGREGATES & VIEWS");
        sb.AppendLine("-- ============================================================================");
        sb.AppendLine(GetChapter4Sql(null, null));
        sb.AppendLine();

        sb.AppendLine("-- ============================================================================");
        sb.AppendLine("-- CHAPTER 5: TRANSACTIONS, AUDIT LOG, TRIGGERS, PROCEDURES, FUNCTIONS & INDEXES");
        sb.AppendLine("-- ============================================================================");
        sb.AppendLine(GetChapter5Sql());
        sb.AppendLine();

        sb.AppendLine("-- ============================================================================");
        sb.AppendLine("-- CHAPTER 6: DATABASE ROLES, BACKUP, TEST CASES & RECONCILIATION");
        sb.AppendLine("-- ============================================================================");
        sb.AppendLine(GetChapter6Sql());
        sb.AppendLine();

        sb.AppendLine("-- ============================================================================");
        sb.AppendLine("-- LIVE DATABASE INSERT SNAPSHOT (CURRENT ROWS INSIDE inventory_db)");
        sb.AppendLine("-- ============================================================================");
        sb.AppendLine(GetLiveDatabaseInsertsSql());

        return sb.ToString();
    }

    public static string GetLiveDatabaseInsertsSql()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"-- Live INSERT Snapshot from `{DatabaseConfig.Database}` ({DatabaseConfig.Server}:{DatabaseConfig.Port})");
        sb.AppendLine($"-- Captured: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"USE `{DatabaseConfig.Database}`;");
        sb.AppendLine();

        try
        {
            using var conn = DatabaseHelper.CreateConnection();
            conn.Open();

            DumpTableInserts(conn, sb, "users",
                new[] { "user_id", "full_name", "username", "password_hash", "role", "status" }, "user_id");
            DumpTableInserts(conn, sb, "categories",
                new[] { "category_id", "category_name", "description" }, "category_id");
            DumpTableInserts(conn, sb, "suppliers",
                new[] { "supplier_id", "supplier_name", "contact_person", "phone", "email", "address" }, "supplier_id");
            DumpTableInserts(conn, sb, "items",
                new[] { "item_id", "item_code", "item_name", "description", "category_id", "unit", "unit_cost", "reorder_level", "quantity_on_hand", "date_added", "created_by", "status" }, "item_id");
            DumpTableInserts(conn, sb, "stock_in",
                new[] { "stock_in_id", "reference_no", "supplier_id", "received_by", "date_received", "remarks" }, "stock_in_id");
            DumpTableInserts(conn, sb, "stock_in_items",
                new[] { "stock_in_item_id", "stock_in_id", "item_id", "quantity", "unit_cost" }, "stock_in_item_id");
            DumpTableInserts(conn, sb, "stock_out",
                new[] { "stock_out_id", "reference_no", "issued_to", "purpose", "issued_by", "date_issued", "remarks" }, "stock_out_id");
            DumpTableInserts(conn, sb, "stock_out_items",
                new[] { "stock_out_item_id", "stock_out_id", "item_id", "quantity" }, "stock_out_item_id");
            DumpTableInserts(conn, sb, "inventory_audit_log",
                new[] { "log_id", "item_id", "old_quantity", "new_quantity", "changed_by", "changed_at" }, "log_id");
        }
        catch (Exception ex)
        {
            sb.AppendLine($"-- Unable to read live rows from MySQL ({ex.Message}).");
            sb.AppendLine("-- Make sure MySQL is running and configured in DB Settings.");
        }

        return sb.ToString();
    }

    private static void DumpTableInserts(MySqlConnection conn, StringBuilder sb, string tableName, string[] columns, string orderBy)
    {
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT {string.Join(", ", columns)} FROM `{tableName}` ORDER BY `{orderBy}` ASC;";
            using var reader = cmd.ExecuteReader();

            var rows = new List<string>();
            while (reader.Read())
            {
                var values = new string[columns.Length];
                for (int i = 0; i < columns.Length; i++)
                {
                    values[i] = FormatSqlValue(reader.GetValue(i));
                }
                rows.Add($"({string.Join(", ", values)})");
            }

            sb.AppendLine($"-- Table: {tableName} ({rows.Count} row{(rows.Count == 1 ? "" : "s")})");
            if (rows.Count == 0)
            {
                sb.AppendLine($"-- (No rows currently in {tableName})");
                sb.AppendLine();
                return;
            }

            sb.AppendLine($"INSERT INTO `{tableName}` ({string.Join(", ", columns)}) VALUES");
            for (int i = 0; i < rows.Count; i++)
            {
                sb.Append(rows[i]);
                sb.AppendLine(i == rows.Count - 1 ? ";" : ",");
            }
            sb.AppendLine();
        }
        catch (Exception ex)
        {
            sb.AppendLine($"-- Skipped `{tableName}`: {ex.Message}");
            sb.AppendLine();
        }
    }

    private static string FormatSqlValue(object? value)
    {
        if (value == null || value == DBNull.Value)
            return "NULL";

        return value switch
        {
            bool b => b ? "1" : "0",
            byte or sbyte or short or ushort or int or uint or long or ulong => Convert.ToString(value, CultureInfo.InvariantCulture)!,
            float or double or decimal => Convert.ToDecimal(value, CultureInfo.InvariantCulture).ToString("0.##", CultureInfo.InvariantCulture),
            DateTime dt => dt.TimeOfDay == TimeSpan.Zero
                ? $"'{dt:yyyy-MM-dd}'"
                : $"'{dt:yyyy-MM-dd HH:mm:ss}'",
            _ => $"'{value.ToString()!.Replace("\\", "\\\\").Replace("'", "''")}'"
        };
    }

    private static string GetChapter1And2Sql() =>
@"-- ================================================================
-- CHAPTER 1 & 2: ENTITIES, CARDINALITY & BUSINESS RULES CHECKS
-- ================================================================
-- Core Entities (3NF):
--   USERS, CATEGORIES, SUPPLIERS, ITEMS,
--   STOCK_IN, STOCK_IN_ITEMS, STOCK_OUT, STOCK_OUT_ITEMS
-- Support Entity (Chapter 5):
--   INVENTORY_AUDIT_LOG

-- FR-09 / BR-06: Live inventory status with Low Stock & Out of Stock flags
SELECT item_code, item_name, category_name, unit,
       quantity_on_hand, reorder_level, stock_status
FROM v_inventory_status
ORDER BY item_code;

-- FR-10: List items at or below their reorder level
SELECT item_code, item_name, category_name, quantity_on_hand, reorder_level, stock_status
FROM v_low_stock_items
ORDER BY quantity_on_hand ASC;

-- FR-12 / BR-07: Check transactions with the user who encoded each record
SELECT si.reference_no, si.date_received, s.supplier_name, u.full_name AS encoded_by
FROM stock_in si
JOIN suppliers s ON s.supplier_id = si.supplier_id
JOIN users u     ON u.user_id     = si.received_by
ORDER BY si.date_received DESC;";

    private static string GetChapter3Sql() =>
@"-- ================================================================
-- CHAPTER 3: SCHEMA (3NF), CORE TRIGGERS, VIEW & SAMPLE INSERTS
-- ================================================================
CREATE DATABASE IF NOT EXISTS inventory_db CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE inventory_db;

CREATE TABLE IF NOT EXISTS users (
  user_id INT AUTO_INCREMENT PRIMARY KEY,
  full_name VARCHAR(100) NOT NULL,
  username VARCHAR(50) NOT NULL UNIQUE,
  password_hash VARCHAR(255) NOT NULL,
  role ENUM('Admin','Staff') NOT NULL DEFAULT 'Staff',
  status ENUM('Active','Inactive') NOT NULL DEFAULT 'Active'
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS categories (
  category_id INT AUTO_INCREMENT PRIMARY KEY,
  category_name VARCHAR(80) NOT NULL UNIQUE,
  description VARCHAR(255)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS suppliers (
  supplier_id INT AUTO_INCREMENT PRIMARY KEY,
  supplier_name VARCHAR(100) NOT NULL UNIQUE,
  contact_person VARCHAR(100),
  phone VARCHAR(20),
  email VARCHAR(100),
  address VARCHAR(255)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS items (
  item_id INT AUTO_INCREMENT PRIMARY KEY,
  item_code VARCHAR(20) NOT NULL UNIQUE,
  item_name VARCHAR(120) NOT NULL,
  description VARCHAR(255),
  category_id INT NOT NULL,
  unit VARCHAR(20) NOT NULL,
  unit_cost DECIMAL(10,2) NOT NULL CHECK (unit_cost >= 0),
  reorder_level INT NOT NULL DEFAULT 10 CHECK (reorder_level >= 0),
  quantity_on_hand INT NOT NULL DEFAULT 0 CHECK (quantity_on_hand >= 0),
  date_added DATE NOT NULL,
  created_by INT,
  status ENUM('Active','Inactive') NOT NULL DEFAULT 'Active',
  FOREIGN KEY (category_id) REFERENCES categories(category_id),
  FOREIGN KEY (created_by) REFERENCES users(user_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS stock_in (
  stock_in_id INT AUTO_INCREMENT PRIMARY KEY,
  reference_no VARCHAR(30) NOT NULL UNIQUE,
  supplier_id INT NOT NULL,
  received_by INT NOT NULL,
  date_received DATE NOT NULL,
  remarks VARCHAR(255),
  FOREIGN KEY (supplier_id) REFERENCES suppliers(supplier_id),
  FOREIGN KEY (received_by) REFERENCES users(user_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS stock_in_items (
  stock_in_item_id INT AUTO_INCREMENT PRIMARY KEY,
  stock_in_id INT NOT NULL,
  item_id INT NOT NULL,
  quantity INT NOT NULL CHECK (quantity > 0),
  unit_cost DECIMAL(10,2) NOT NULL CHECK (unit_cost >= 0),
  FOREIGN KEY (stock_in_id) REFERENCES stock_in(stock_in_id) ON DELETE CASCADE,
  FOREIGN KEY (item_id) REFERENCES items(item_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS stock_out (
  stock_out_id INT AUTO_INCREMENT PRIMARY KEY,
  reference_no VARCHAR(30) NOT NULL UNIQUE,
  issued_to VARCHAR(100) NOT NULL,
  purpose VARCHAR(150),
  issued_by INT NOT NULL,
  date_issued DATE NOT NULL,
  remarks VARCHAR(255),
  FOREIGN KEY (issued_by) REFERENCES users(user_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS stock_out_items (
  stock_out_item_id INT AUTO_INCREMENT PRIMARY KEY,
  stock_out_id INT NOT NULL,
  item_id INT NOT NULL,
  quantity INT NOT NULL CHECK (quantity > 0),
  FOREIGN KEY (stock_out_id) REFERENCES stock_out(stock_out_id) ON DELETE CASCADE,
  FOREIGN KEY (item_id) REFERENCES items(item_id)
) ENGINE=InnoDB;

DELIMITER $$
CREATE TRIGGER trg_stock_in_after_insert
AFTER INSERT ON stock_in_items FOR EACH ROW
BEGIN
  UPDATE items SET quantity_on_hand = quantity_on_hand + NEW.quantity
  WHERE item_id = NEW.item_id;
END$$

CREATE TRIGGER trg_stock_out_before_insert
BEFORE INSERT ON stock_out_items FOR EACH ROW
BEGIN
  IF NEW.quantity > (SELECT quantity_on_hand FROM items WHERE item_id = NEW.item_id) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Insufficient stock for this item';
  END IF;
END$$

CREATE TRIGGER trg_stock_out_after_insert
AFTER INSERT ON stock_out_items FOR EACH ROW
BEGIN
  UPDATE items SET quantity_on_hand = quantity_on_hand - NEW.quantity
  WHERE item_id = NEW.item_id;
END$$
DELIMITER ;

CREATE OR REPLACE VIEW v_inventory_status AS
SELECT i.item_code, i.item_name, c.category_name, i.unit,
       i.quantity_on_hand, i.reorder_level,
       CASE WHEN i.quantity_on_hand = 0 THEN 'Out of Stock'
            WHEN i.quantity_on_hand <= i.reorder_level THEN 'Low Stock'
            ELSE 'In Stock' END AS stock_status
FROM items i JOIN categories c ON c.category_id = i.category_id
WHERE i.status = 'Active';

-- Chapter 3 Sample Records (INSERT Statements)
INSERT INTO users (full_name, username, password_hash, role) VALUES
('Maria Santos', 'admin', SHA2('admin123',256), 'Admin'),
('Juan Dela Cruz', 'jdelacruz', SHA2('staff123',256), 'Staff'),
('Ana Reyes', 'areyes', SHA2('staff456',256), 'Staff');

INSERT INTO categories (category_name, description) VALUES
('Office Supplies', 'Paper, pens, and desk items'),
('Electronics', 'Computer accessories and devices'),
('Cleaning Supplies', 'Sanitation and janitorial items'),
('Printing Supplies', 'Ink and toner');

INSERT INTO suppliers (supplier_name, contact_person, phone, email, address) VALUES
('Davao Office Depot', 'Carlo Mendoza', '09171234567', 'sales@davaooffice.example', 'Davao City'),
('TechHub Trading', 'Liza Ramos', '09281234567', 'liza@techhub.example', 'Davao City'),
('CleanPro Supplies', 'Ramon Cruz', '09391234567', 'ramon@cleanpro.example', 'Tagum City');

INSERT INTO items (item_code, item_name, description, category_id, unit, unit_cost, reorder_level, date_added, created_by) VALUES
('ITM-001', 'Bond Paper A4', '70gsm, 500 sheets', 1, 'ream', 250.00, 20, '2026-10-05', 2),
('ITM-002', 'Ballpoint Pen (Blue)', 'Box of 50', 1, 'box', 120.00, 10, '2026-10-05', 2),
('ITM-003', 'Stapler', 'Standard size', 1, 'pc', 180.00, 5, '2026-10-05', 2),
('ITM-004', 'Printer Ink (Black)', '70ml bottle', 4, 'bottle', 320.00, 8, '2026-10-12', 3),
('ITM-005', 'USB Flash Drive 32GB', 'USB 3.0', 2, 'pc', 350.00, 10, '2026-10-12', 3),
('ITM-006', 'HDMI Cable', '1.5 meters', 2, 'pc', 220.00, 5, '2026-10-12', 3),
('ITM-007', 'Alcohol 70%', '500 ml bottle', 3, 'bottle', 85.00, 15, '2026-10-20', 2),
('ITM-008', 'Tissue Paper', '2-ply, 12 rolls', 3, 'pack', 60.00, 20, '2026-10-20', 2);

INSERT INTO stock_in (reference_no, supplier_id, received_by, date_received, remarks) VALUES
('SI-2026-0001', 1, 2, '2026-10-05', 'Initial office supplies delivery'),
('SI-2026-0002', 2, 3, '2026-10-12', 'Electronics and ink delivery'),
('SI-2026-0003', 3, 2, '2026-10-20', 'Cleaning supplies delivery');

INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost) VALUES
(1, 1, 100, 250.00), (1, 2, 50, 120.00), (1, 3, 15, 180.00),
(2, 5, 30, 350.00), (2, 6, 20, 220.00), (2, 4, 25, 320.00),
(3, 7, 60, 85.00), (3, 8, 80, 60.00);

INSERT INTO stock_out (reference_no, issued_to, purpose, issued_by, date_issued, remarks) VALUES
('SO-2026-0001', 'Registrar''s Office', 'Monthly office supplies', 2, '2026-10-15', NULL),
('SO-2026-0002', 'IT Laboratory', 'Lab equipment replenishment', 3, '2026-10-25', NULL),
('SO-2026-0003', 'Janitorial Services', 'Sanitation supplies', 2, '2026-10-28', NULL);

INSERT INTO stock_out_items (stock_out_id, item_id, quantity) VALUES
(1, 1, 30), (1, 2, 10), (1, 3, 3),
(2, 5, 8), (2, 6, 5), (2, 4, 20),
(3, 7, 50);

-- Chapter 3 Illustrative Examples (ITM-009, SI-2026-0004, SO-2026-0004)
INSERT INTO items (item_code, item_name, description, category_id, unit, unit_cost, reorder_level, date_added, created_by)
VALUES ('ITM-009', 'Whiteboard Marker', 'Black, box of 12', 1, 'box', 150.00, 10, CURDATE(), 2);

INSERT INTO stock_in (reference_no, supplier_id, received_by, date_received)
VALUES ('SI-2026-0004', 1, 2, CURDATE());
INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost)
VALUES (LAST_INSERT_ID(), 9, 40, 150.00);

INSERT INTO stock_out (reference_no, issued_to, purpose, issued_by, date_issued)
VALUES ('SO-2026-0004', 'Faculty Room', 'Classroom use', 2, CURDATE());
INSERT INTO stock_out_items (stock_out_id, item_id, quantity)
VALUES (LAST_INSERT_ID(), 9, 15);";

    private static string GetChapter4Sql(string? activeReportTitle, string? activeReportSql)
    {
        var header = string.IsNullOrWhiteSpace(activeReportSql)
            ? ""
            : $@"-- ★ Currently Selected Report Query: {activeReportTitle}
{activeReportSql.TrimEnd(';')};

-- ----------------------------------------------------------------------------

";
        return header +
@"-- ================================================================
-- CHAPTER 4: CRUD OPERATIONS & ADVANCED SQL ANALYTICS
-- ================================================================

-- [CREATE] Add Item (ItemRepository.AddAsync)
INSERT INTO items (item_code, item_name, description, category_id, unit, unit_cost, reorder_level, date_added, created_by, status)
VALUES (@code, @name, @desc, @category_id, @unit, @unit_cost, @reorder_level, CURDATE(), @created_by, 'Active');

-- [CREATE] Add Category / Supplier
INSERT INTO categories (category_name, description) VALUES (@name, @desc);
INSERT INTO suppliers (supplier_name, contact_person, phone, email, address) VALUES (@name, @contact, @phone, @email, @address);

-- [RETRIEVE] Dashboard KPI Summary Query
SELECT
    (SELECT COUNT(*) FROM items WHERE status = 'Active') AS total_items,
    (SELECT COALESCE(SUM(quantity_on_hand), 0) FROM items WHERE status = 'Active') AS total_units,
    (SELECT COALESCE(SUM(unit_cost * quantity_on_hand), 0) FROM items WHERE status = 'Active') AS total_val,
    (SELECT COUNT(*) FROM items WHERE status = 'Active' AND quantity_on_hand <= reorder_level AND quantity_on_hand > 0) AS low_stock,
    (SELECT COUNT(*) FROM items WHERE status = 'Active' AND quantity_on_hand = 0) AS out_of_stock,
    (SELECT COUNT(*) FROM suppliers) AS total_suppliers,
    (SELECT COUNT(*) FROM categories) AS total_categories;

-- [UPDATE] Edit Item Details (quantity_on_hand updated only via Stock-In/Out triggers)
UPDATE items
SET item_code = @code, item_name = @name, description = @desc,
    category_id = @category_id, unit = @unit, unit_cost = @unit_cost, reorder_level = @reorder_level
WHERE item_id = @id;

-- [SOFT DELETE] Deactivate Item (BR-08)
UPDATE items SET status = 'Inactive' WHERE item_id = @id;

-- ----------------------------------------------------------------
-- Chapter 4 Advanced SQL: JOINs, Subqueries, Aggregates & Views
-- ----------------------------------------------------------------
-- 1. Multi-Table JOIN: Stock-In Audit Report
SELECT si.reference_no     AS 'Reference No',
       si.date_received    AS 'Date Received',
       s.supplier_name     AS 'Supplier',
       u.full_name         AS 'Received By',
       i.item_name         AS 'Item',
       sii.quantity        AS 'Qty',
       sii.unit_cost       AS 'Unit Cost'
FROM   stock_in si
JOIN   suppliers s        ON s.supplier_id  = si.supplier_id
JOIN   users u            ON u.user_id      = si.received_by
JOIN   stock_in_items sii ON sii.stock_in_id = si.stock_in_id
JOIN   items i            ON i.item_id      = sii.item_id
ORDER  BY si.date_received DESC, i.item_name;

-- 2. LEFT JOIN: Items Never Issued
SELECT i.item_code AS 'Item Code', i.item_name AS 'Item Name', i.quantity_on_hand AS 'Stock on Hand'
FROM   items i
LEFT JOIN stock_out_items soi ON soi.item_id = i.item_id
WHERE  soi.stock_out_item_id IS NULL
ORDER  BY i.item_code;

-- 3. Scalar Subquery: Below Average Stock
SELECT item_code AS 'Item Code', item_name AS 'Item Name', quantity_on_hand AS 'Stock on Hand',
       (SELECT ROUND(AVG(quantity_on_hand),1) FROM items) AS 'System Average'
FROM   items
WHERE  quantity_on_hand < (SELECT AVG(quantity_on_hand) FROM items)
ORDER  BY quantity_on_hand ASC;

-- 4. Correlated Subquery: Total Quantity Issued per Item
SELECT i.item_code AS 'Item Code', i.item_name AS 'Item Name', i.unit AS 'Unit',
       (SELECT COALESCE(SUM(soi.quantity), 0) FROM stock_out_items soi WHERE soi.item_id = i.item_id) AS 'Total Qty Issued'
FROM   items i
ORDER  BY `Total Qty Issued` DESC, i.item_code;

-- 5. Aggregate Functions: Inventory Value by Category
SELECT c.category_name AS 'Category', COUNT(i.item_id) AS 'Item Count',
       SUM(i.quantity_on_hand) AS 'Total Units', ROUND(AVG(i.unit_cost),2) AS 'Avg Unit Cost (₱)',
       SUM(i.quantity_on_hand * i.unit_cost) AS 'Inventory Value (₱)'
FROM   categories c
JOIN   items i ON i.category_id = c.category_id
GROUP  BY c.category_id, c.category_name
ORDER  BY `Inventory Value (₱)` DESC;

-- 6. GROUP BY + HAVING: Categories with Total Stock < 50
SELECT c.category_name AS 'Category', SUM(i.quantity_on_hand) AS 'Total Units in Stock', COUNT(i.item_id) AS 'Item Count'
FROM   categories c
JOIN   items i ON i.category_id = c.category_id
GROUP  BY c.category_id, c.category_name
HAVING SUM(i.quantity_on_hand) < 50
ORDER  BY `Total Units in Stock` ASC;

-- 7. SQL Views
SELECT * FROM v_inventory_status;
SELECT * FROM v_low_stock_items ORDER BY quantity_on_hand ASC;
SELECT * FROM v_supplier_purchase_summary ORDER BY total_purchases DESC;
SELECT * FROM v_stock_movement ORDER BY movement_date DESC, reference_no DESC;";
    }

    private static string GetChapter5Sql() =>
@"-- ================================================================
-- CHAPTER 5: TRANSACTION MANAGEMENT & ADVANCED DATABASE OPERATIONS
-- ================================================================
USE inventory_db;

-- 5.1 Transactional Process 1: Stock-In (Receiving Items from a Supplier)
START TRANSACTION;
INSERT INTO stock_in (reference_no, supplier_id, received_by, date_received, remarks)
VALUES ('SI-2026-0005', 2, 3, CURDATE(), 'Restock of low-stock items');
SET @sid = LAST_INSERT_ID();
INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost) VALUES (@sid, 4, 20, 320.00);
INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost) VALUES (@sid, 6, 10, 220.00);
COMMIT;

-- 5.2 Transactional Process 2: Stock-Out (Issuing Items)
START TRANSACTION;
INSERT INTO stock_out (reference_no, issued_to, purpose, issued_by, date_issued)
VALUES ('SO-2026-0005', 'Faculty Room', 'Classroom use', 2, CURDATE());
SET @oid = LAST_INSERT_ID();
INSERT INTO stock_out_items (stock_out_id, item_id, quantity) VALUES (@oid, 1, 15);
INSERT INTO stock_out_items (stock_out_id, item_id, quantity) VALUES (@oid, 2, 5);
COMMIT;

-- 5.3 Transactional Process 3: Registering a New Item with Opening Stock
START TRANSACTION;
INSERT INTO items (item_code, item_name, description, category_id, unit,
                   unit_cost, reorder_level, date_added, created_by)
VALUES ('ITM-010', 'Long Folder', 'Pack of 100', 1, 'pack', 95.00, 10, CURDATE(), 2);
SET @new_item = LAST_INSERT_ID();
INSERT INTO stock_in (reference_no, supplier_id, received_by, date_received, remarks)
VALUES ('SI-2026-0006', 1, 2, CURDATE(), 'Opening stock for new item');
INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost)
VALUES (LAST_INSERT_ID(), @new_item, 30, 95.00);
COMMIT;

-- 5.4 Explicit ROLLBACK Demonstration
START TRANSACTION;
INSERT INTO stock_in (reference_no, supplier_id, received_by, date_received)
VALUES ('SI-2026-0090', 2, 3, CURDATE());
INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost)
VALUES (LAST_INSERT_ID(), 5, 50, 350.00);
ROLLBACK;

-- 5.6 Audit Table & Guard Triggers (Appendix A.3)
CREATE TABLE IF NOT EXISTS inventory_audit_log (
  log_id INT AUTO_INCREMENT PRIMARY KEY,
  item_id INT NOT NULL,
  old_quantity INT NOT NULL,
  new_quantity INT NOT NULL,
  changed_by VARCHAR(100) NOT NULL,
  changed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (item_id) REFERENCES items(item_id)
) ENGINE=InnoDB;

DELIMITER $$
CREATE TRIGGER trg_items_after_update_audit
AFTER UPDATE ON items FOR EACH ROW
BEGIN
  IF NEW.quantity_on_hand <> OLD.quantity_on_hand THEN
    INSERT INTO inventory_audit_log (item_id, old_quantity, new_quantity, changed_by)
    VALUES (NEW.item_id, OLD.quantity_on_hand, NEW.quantity_on_hand, USER());
  END IF;
END$$

CREATE TRIGGER trg_stock_in_before_delete
BEFORE DELETE ON stock_in FOR EACH ROW
BEGIN
  SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-in records cannot be deleted (BR-08)';
END$$

CREATE TRIGGER trg_stock_in_items_before_delete
BEFORE DELETE ON stock_in_items FOR EACH ROW
BEGIN
  SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-in lines cannot be deleted (BR-08)';
END$$

CREATE TRIGGER trg_stock_out_before_delete
BEFORE DELETE ON stock_out FOR EACH ROW
BEGIN
  SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-out records cannot be deleted (BR-08)';
END$$

CREATE TRIGGER trg_stock_out_items_before_delete
BEFORE DELETE ON stock_out_items FOR EACH ROW
BEGIN
  SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-out lines cannot be deleted (BR-08)';
END$$

CREATE TRIGGER trg_stock_in_items_before_update
BEFORE UPDATE ON stock_in_items FOR EACH ROW
BEGIN
  SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-in lines cannot be edited; record a new transaction (BR-08)';
END$$

CREATE TRIGGER trg_stock_out_items_before_update
BEFORE UPDATE ON stock_out_items FOR EACH ROW
BEGIN
  SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-out lines cannot be edited; record a new transaction (BR-08)';
END$$

-- 5.5 Stored Functions & Procedures
CREATE FUNCTION fn_stock_status(p_quantity INT, p_reorder_level INT)
RETURNS VARCHAR(12) DETERMINISTIC
BEGIN
  RETURN CASE WHEN p_quantity = 0 THEN 'Out of Stock'
              WHEN p_quantity <= p_reorder_level THEN 'Low Stock'
              ELSE 'In Stock' END;
END$$

CREATE FUNCTION fn_item_stock_value(p_item_id INT)
RETURNS DECIMAL(12,2) READS SQL DATA
BEGIN
  DECLARE v_value DECIMAL(12,2);
  SELECT quantity_on_hand * unit_cost INTO v_value FROM items WHERE item_id = p_item_id;
  RETURN COALESCE(v_value, 0);
END$$

CREATE PROCEDURE sp_record_stock_in(
  IN p_reference_no VARCHAR(30), IN p_supplier_id INT, IN p_user_id INT,
  IN p_item_id INT, IN p_quantity INT, IN p_unit_cost DECIMAL(10,2))
BEGIN
  DECLARE EXIT HANDLER FOR SQLEXCEPTION BEGIN ROLLBACK; RESIGNAL; END;
  START TRANSACTION;
    INSERT INTO stock_in (reference_no, supplier_id, received_by, date_received)
    VALUES (p_reference_no, p_supplier_id, p_user_id, CURDATE());
    INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost)
    VALUES (LAST_INSERT_ID(), p_item_id, p_quantity, p_unit_cost);
  COMMIT;
END$$

CREATE PROCEDURE sp_record_stock_out(
  IN p_reference_no VARCHAR(30), IN p_issued_to VARCHAR(100), IN p_purpose VARCHAR(150),
  IN p_user_id INT, IN p_item_id INT, IN p_quantity INT)
BEGIN
  DECLARE EXIT HANDLER FOR SQLEXCEPTION BEGIN ROLLBACK; RESIGNAL; END;
  START TRANSACTION;
    INSERT INTO stock_out (reference_no, issued_to, purpose, issued_by, date_issued)
    VALUES (p_reference_no, p_issued_to, p_purpose, p_user_id, CURDATE());
    INSERT INTO stock_out_items (stock_out_id, item_id, quantity)
    VALUES (LAST_INSERT_ID(), p_item_id, p_quantity);
  COMMIT;
END$$

CREATE PROCEDURE sp_item_history(IN p_item_code VARCHAR(20))
BEGIN
  SELECT movement_type, reference_no, movement_date, quantity, party, encoded_by
  FROM v_stock_movement WHERE item_code = p_item_code
  ORDER BY movement_date, reference_no;
END$$
DELIMITER ;

-- 5.7 Performance Indexes
CREATE INDEX idx_stock_in_date   ON stock_in (date_received);
CREATE INDEX idx_stock_out_date  ON stock_out (date_issued);
CREATE INDEX idx_items_name      ON items (item_name);
CREATE INDEX idx_audit_item_date ON inventory_audit_log (item_id, changed_at);

-- 5.8 SQL Injection Prevention (Parameterized Prepared Statement)
PREPARE s2 FROM 'SELECT user_id, username, role FROM users WHERE username=? AND password_hash=SHA2(?,256) AND status=''Active''';";

    private static string GetChapter6Sql() =>
@"-- ================================================================
-- CHAPTER 6: DATABASE ADMINISTRATION, ROLES, BACKUP & TESTING
-- ================================================================
USE inventory_db;

-- 6.1 Database Roles, Privileges & Accounts (Appendix A.4)
DROP USER IF EXISTS 'ims_admin_user'@'localhost';
DROP USER IF EXISTS 'ims_staff_user'@'localhost';
DROP USER IF EXISTS 'ims_report_user'@'localhost';
DROP ROLE IF EXISTS ims_admin;
DROP ROLE IF EXISTS ims_staff;
DROP ROLE IF EXISTS ims_report;

CREATE ROLE ims_admin;
CREATE ROLE ims_staff;
CREATE ROLE ims_report;

GRANT ALL PRIVILEGES ON inventory_db.* TO ims_admin;

GRANT SELECT ON inventory_db.items TO ims_staff;
GRANT SELECT ON inventory_db.categories TO ims_staff;
GRANT SELECT ON inventory_db.suppliers TO ims_staff;
GRANT SELECT ON inventory_db.stock_in TO ims_staff;
GRANT SELECT ON inventory_db.stock_in_items TO ims_staff;
GRANT SELECT ON inventory_db.stock_out TO ims_staff;
GRANT SELECT ON inventory_db.stock_out_items TO ims_staff;
GRANT SELECT ON inventory_db.v_inventory_status TO ims_staff;
GRANT SELECT ON inventory_db.v_low_stock_items TO ims_staff;
GRANT SELECT ON inventory_db.v_supplier_purchase_summary TO ims_staff;
GRANT SELECT ON inventory_db.v_stock_movement TO ims_staff;
GRANT SELECT (user_id, full_name, username, password_hash, role, status) ON inventory_db.users TO ims_staff;
GRANT INSERT ON inventory_db.items TO ims_staff;
GRANT INSERT ON inventory_db.categories TO ims_staff;
GRANT INSERT ON inventory_db.suppliers TO ims_staff;
GRANT INSERT ON inventory_db.stock_in TO ims_staff;
GRANT INSERT ON inventory_db.stock_in_items TO ims_staff;
GRANT INSERT ON inventory_db.stock_out TO ims_staff;
GRANT INSERT ON inventory_db.stock_out_items TO ims_staff;
GRANT UPDATE (item_code, item_name, description, category_id, unit, unit_cost, reorder_level, status)
ON inventory_db.items TO ims_staff;
GRANT UPDATE ON inventory_db.categories TO ims_staff;
GRANT UPDATE ON inventory_db.suppliers TO ims_staff;
GRANT DELETE ON inventory_db.items TO ims_staff;
GRANT EXECUTE ON inventory_db.* TO ims_staff;

GRANT SELECT ON inventory_db.v_inventory_status TO ims_report;
GRANT SELECT ON inventory_db.v_low_stock_items TO ims_report;
GRANT SELECT ON inventory_db.v_supplier_purchase_summary TO ims_report;
GRANT SELECT ON inventory_db.v_stock_movement TO ims_report;

CREATE USER 'ims_admin_user'@'localhost'  IDENTIFIED BY 'Admin#IMS2026';
CREATE USER 'ims_staff_user'@'localhost'  IDENTIFIED BY 'Staff#IMS2026';
CREATE USER 'ims_report_user'@'localhost' IDENTIFIED BY 'Report#IMS2026';

GRANT ims_admin  TO 'ims_admin_user'@'localhost';
GRANT ims_staff  TO 'ims_staff_user'@'localhost';
GRANT ims_report TO 'ims_report_user'@'localhost';
SET DEFAULT ROLE ims_admin  FOR 'ims_admin_user'@'localhost';
SET DEFAULT ROLE ims_staff  FOR 'ims_staff_user'@'localhost';
SET DEFAULT ROLE ims_report FOR 'ims_report_user'@'localhost';

-- 6.2 Backup & Checksum Verification
-- mysqldump -u root -p --port=3307 --routines --triggers --events --single-transaction inventory_db > inventory_db_backup.sql
CHECKSUM TABLE users, categories, suppliers, items, stock_in, stock_in_items, stock_out, stock_out_items;

-- 6.4 Stock Reconciliation Check (Recorded vs Computed)
SELECT i.item_code, i.item_name, i.quantity_on_hand AS recorded,
       COALESCE((SELECT SUM(quantity) FROM stock_in_items  WHERE item_id = i.item_id), 0)
     - COALESCE((SELECT SUM(quantity) FROM stock_out_items WHERE item_id = i.item_id), 0) AS computed
FROM items i ORDER BY i.item_code;

-- 6.4 Orphan & Range Integrity Checks
SELECT COUNT(*) AS orphan_stock_in_lines FROM stock_in_items sii LEFT JOIN stock_in si ON si.stock_in_id = sii.stock_in_id WHERE si.stock_in_id IS NULL;
SELECT COUNT(*) AS orphan_stock_out_lines FROM stock_out_items soi LEFT JOIN stock_out so ON so.stock_out_id = soi.stock_out_id WHERE so.stock_out_id IS NULL;
SELECT COUNT(*) AS negative_stock_items FROM items WHERE quantity_on_hand < 0;

-- Audit Log Verification
SELECT l.log_id, i.item_code, l.old_quantity, l.new_quantity, l.changed_by, l.changed_at
FROM inventory_audit_log l
JOIN items i ON i.item_id = l.item_id
ORDER BY l.log_id ASC;";
}
