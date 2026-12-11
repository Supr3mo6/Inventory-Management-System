using MySqlConnector;

namespace ProductInventorySystem.Data;

public static class DatabaseHelper
{
    public static async Task<(bool Success, string Message)> TestConnectionAsync()
    {
        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.GetConnectionString(includeDatabase: false));
            await connection.OpenAsync();
            return (true, "Connection successful! MySQL server is reachable.");
        }
        catch (MySqlException ex)
        {
            var hint = ex.Number switch
            {
                1045 => $"Access Denied for user '{DatabaseConfig.UserId}'. Please verify your password in Database Settings.",
                1042 or 0 => $"Unable to reach MySQL on {DatabaseConfig.Server}:{DatabaseConfig.Port}. Make sure MySQL Server / MySQL Workbench service is running.",
                _ => $"Check your MySQL settings (Port {DatabaseConfig.Port}, User: {DatabaseConfig.UserId})."
            };
            return (false, $"MySQL connection failed: {ex.Message}\n\nHint: {hint}");
        }
        catch (Exception ex)
        {
            return (false, $"Connection error: {ex.Message}");
        }
    }

    public static async Task<(bool Success, string Message)> InitializeDatabaseAsync()
    {
        try
        {
            // 1. Ensure Database exists
            var serverConnString = DatabaseConfig.GetConnectionString(includeDatabase: false);
            await using (var serverConn = new MySqlConnection(serverConnString))
            {
                await serverConn.OpenAsync();
                await using var createDbCmd = serverConn.CreateCommand();
                createDbCmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{DatabaseConfig.Database}` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;";
                await createDbCmd.ExecuteNonQueryAsync();
            }

            // 2. Connect to the database and create tables
            var dbConnString = DatabaseConfig.GetConnectionString(includeDatabase: true);
            await using (var dbConn = new MySqlConnection(dbConnString))
            {
                await dbConn.OpenAsync();

                // Tables creation
                var tablesSql = @"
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

                CREATE TABLE IF NOT EXISTS inventory_audit_log (
                  log_id INT AUTO_INCREMENT PRIMARY KEY,
                  item_id INT NOT NULL,
                  old_quantity INT NOT NULL,
                  new_quantity INT NOT NULL,
                  changed_by VARCHAR(100) NOT NULL,
                  changed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                  FOREIGN KEY (item_id) REFERENCES items(item_id)
                ) ENGINE=InnoDB;";

                await using (var cmd = dbConn.CreateCommand())
                {
                    cmd.CommandText = tablesSql;
                    await cmd.ExecuteNonQueryAsync();
                }

                // Triggers creation (Execute individually to support MariaDB/MySQL syntax)
                string[] triggers = {
                    @"DROP TRIGGER IF EXISTS trg_stock_in_after_insert;",
                    @"CREATE TRIGGER trg_stock_in_after_insert
                      AFTER INSERT ON stock_in_items FOR EACH ROW
                      BEGIN
                        UPDATE items SET quantity_on_hand = quantity_on_hand + NEW.quantity
                        WHERE item_id = NEW.item_id;
                      END;",

                    @"DROP TRIGGER IF EXISTS trg_stock_out_before_insert;",
                    @"CREATE TRIGGER trg_stock_out_before_insert
                      BEFORE INSERT ON stock_out_items FOR EACH ROW
                      BEGIN
                        IF NEW.quantity > (SELECT quantity_on_hand FROM items WHERE item_id = NEW.item_id) THEN
                          SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Insufficient stock for this item';
                        END IF;
                      END;",

                    @"DROP TRIGGER IF EXISTS trg_stock_out_after_insert;",
                    @"CREATE TRIGGER trg_stock_out_after_insert
                      AFTER INSERT ON stock_out_items FOR EACH ROW
                      BEGIN
                        UPDATE items SET quantity_on_hand = quantity_on_hand - NEW.quantity
                        WHERE item_id = NEW.item_id;
                      END;",

                    // Chapter 5: Audit & BR-08 Guard Triggers
                    @"DROP TRIGGER IF EXISTS trg_items_after_update_audit;",
                    @"CREATE TRIGGER trg_items_after_update_audit
                      AFTER UPDATE ON items FOR EACH ROW
                      BEGIN
                        IF NEW.quantity_on_hand <> OLD.quantity_on_hand THEN
                          INSERT INTO inventory_audit_log (item_id, old_quantity, new_quantity, changed_by)
                          VALUES (NEW.item_id, OLD.quantity_on_hand, NEW.quantity_on_hand, USER());
                        END IF;
                      END;",

                    @"DROP TRIGGER IF EXISTS trg_stock_in_before_delete;",
                    @"CREATE TRIGGER trg_stock_in_before_delete
                      BEFORE DELETE ON stock_in FOR EACH ROW
                      BEGIN
                        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-in records cannot be deleted (BR-08)';
                      END;",

                    @"DROP TRIGGER IF EXISTS trg_stock_in_items_before_delete;",
                    @"CREATE TRIGGER trg_stock_in_items_before_delete
                      BEFORE DELETE ON stock_in_items FOR EACH ROW
                      BEGIN
                        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-in lines cannot be deleted (BR-08)';
                      END;",

                    @"DROP TRIGGER IF EXISTS trg_stock_out_before_delete;",
                    @"CREATE TRIGGER trg_stock_out_before_delete
                      BEFORE DELETE ON stock_out FOR EACH ROW
                      BEGIN
                        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-out records cannot be deleted (BR-08)';
                      END;",

                    @"DROP TRIGGER IF EXISTS trg_stock_out_items_before_delete;",
                    @"CREATE TRIGGER trg_stock_out_items_before_delete
                      BEFORE DELETE ON stock_out_items FOR EACH ROW
                      BEGIN
                        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-out lines cannot be deleted (BR-08)';
                      END;",

                    @"DROP TRIGGER IF EXISTS trg_stock_in_items_before_update;",
                    @"CREATE TRIGGER trg_stock_in_items_before_update
                      BEFORE UPDATE ON stock_in_items FOR EACH ROW
                      BEGIN
                        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-in lines cannot be edited; record a new transaction (BR-08)';
                      END;",

                    @"DROP TRIGGER IF EXISTS trg_stock_out_items_before_update;",
                    @"CREATE TRIGGER trg_stock_out_items_before_update
                      BEFORE UPDATE ON stock_out_items FOR EACH ROW
                      BEGIN
                        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Stock-out lines cannot be edited; record a new transaction (BR-08)';
                      END;"
                };

                foreach (var triggerSql in triggers)
                {
                    try
                    {
                        await using var trgCmd = dbConn.CreateCommand();
                        trgCmd.CommandText = triggerSql;
                        await trgCmd.ExecuteNonQueryAsync();
                    }
                    catch
                    {
                        // Some hosting setups might require SUPER privilege for triggers, keep going
                    }
                }

                // Chapter 5: Stored Functions & Procedures (Section 5.5)
                string[] routines = {
                    @"DROP FUNCTION IF EXISTS fn_stock_status;",
                    @"CREATE FUNCTION fn_stock_status(p_quantity INT, p_reorder_level INT)
                      RETURNS VARCHAR(12) DETERMINISTIC
                      BEGIN
                        RETURN CASE WHEN p_quantity = 0 THEN 'Out of Stock'
                                    WHEN p_quantity <= p_reorder_level THEN 'Low Stock'
                                    ELSE 'In Stock' END;
                      END;",

                    @"DROP FUNCTION IF EXISTS fn_item_stock_value;",
                    @"CREATE FUNCTION fn_item_stock_value(p_item_id INT)
                      RETURNS DECIMAL(12,2) READS SQL DATA
                      BEGIN
                        DECLARE v_value DECIMAL(12,2);
                        SELECT quantity_on_hand * unit_cost INTO v_value
                        FROM items WHERE item_id = p_item_id;
                        RETURN COALESCE(v_value, 0);
                      END;",

                    @"DROP PROCEDURE IF EXISTS sp_record_stock_in;",
                    @"CREATE PROCEDURE sp_record_stock_in(
                        IN p_reference_no VARCHAR(30), IN p_supplier_id INT, IN p_user_id INT,
                        IN p_item_id INT, IN p_quantity INT, IN p_unit_cost DECIMAL(10,2))
                      BEGIN
                        DECLARE EXIT HANDLER FOR SQLEXCEPTION
                        BEGIN
                          ROLLBACK;
                          RESIGNAL;
                        END;
                        START TRANSACTION;
                          INSERT INTO stock_in (reference_no, supplier_id, received_by, date_received)
                          VALUES (p_reference_no, p_supplier_id, p_user_id, CURDATE());
                          INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost)
                          VALUES (LAST_INSERT_ID(), p_item_id, p_quantity, p_unit_cost);
                        COMMIT;
                      END;",

                    @"DROP PROCEDURE IF EXISTS sp_record_stock_out;",
                    @"CREATE PROCEDURE sp_record_stock_out(
                        IN p_reference_no VARCHAR(30), IN p_issued_to VARCHAR(100), IN p_purpose VARCHAR(150),
                        IN p_user_id INT, IN p_item_id INT, IN p_quantity INT)
                      BEGIN
                        DECLARE EXIT HANDLER FOR SQLEXCEPTION
                        BEGIN
                          ROLLBACK;
                          RESIGNAL;
                        END;
                        START TRANSACTION;
                          INSERT INTO stock_out (reference_no, issued_to, purpose, issued_by, date_issued)
                          VALUES (p_reference_no, p_issued_to, p_purpose, p_user_id, CURDATE());
                          INSERT INTO stock_out_items (stock_out_id, item_id, quantity)
                          VALUES (LAST_INSERT_ID(), p_item_id, p_quantity);
                        COMMIT;
                      END;",

                    @"DROP PROCEDURE IF EXISTS sp_item_history;",
                    @"CREATE PROCEDURE sp_item_history(IN p_item_code VARCHAR(20))
                      BEGIN
                        SELECT movement_type, reference_no, movement_date, quantity, party, encoded_by
                        FROM v_stock_movement
                        WHERE item_code = p_item_code
                        ORDER BY movement_date, reference_no;
                      END;"
                };

                foreach (var routineSql in routines)
                {
                    try
                    {
                        await using var rCmd = dbConn.CreateCommand();
                        rCmd.CommandText = routineSql;
                        await rCmd.ExecuteNonQueryAsync();
                    }
                    catch
                    {
                        // Continue if routine privileges are restricted
                    }
                }

                // Chapter 5: Performance Indexes (Section 5.7)
                (string Table, string Index, string Sql)[] indexes = {
                    ("stock_in", "idx_stock_in_date", "CREATE INDEX idx_stock_in_date ON stock_in (date_received);"),
                    ("stock_out", "idx_stock_out_date", "CREATE INDEX idx_stock_out_date ON stock_out (date_issued);"),
                    ("items", "idx_items_name", "CREATE INDEX idx_items_name ON items (item_name);"),
                    ("inventory_audit_log", "idx_audit_item_date", "CREATE INDEX idx_audit_item_date ON inventory_audit_log (item_id, changed_at);")
                };

                foreach (var (table, idxName, idxSql) in indexes)
                {
                    try
                    {
                        await using var existsCmd = dbConn.CreateCommand();
                        existsCmd.CommandText = "SELECT COUNT(*) FROM information_schema.statistics WHERE table_schema = DATABASE() AND table_name = @t AND index_name = @idx;";
                        existsCmd.Parameters.AddWithValue("@t", table);
                        existsCmd.Parameters.AddWithValue("@idx", idxName);
                        if (Convert.ToInt64(await existsCmd.ExecuteScalarAsync()) == 0)
                        {
                            await using var createIdxCmd = dbConn.CreateCommand();
                            createIdxCmd.CommandText = idxSql;
                            await createIdxCmd.ExecuteNonQueryAsync();
                        }
                    }
                    catch
                    {
                        // Ignore if index creation fails
                    }
                }

                // View creation
                var viewSql = @"
                CREATE OR REPLACE VIEW v_inventory_status AS
                SELECT i.item_code, i.item_name, c.category_name, i.unit,
                       i.quantity_on_hand, i.reorder_level,
                       CASE WHEN i.quantity_on_hand = 0 THEN 'Out of Stock'
                            WHEN i.quantity_on_hand <= i.reorder_level THEN 'Low Stock'
                            ELSE 'In Stock' END AS stock_status
                FROM items i JOIN categories c ON c.category_id = i.category_id
                WHERE i.status = 'Active';";

                await using (var viewCmd = dbConn.CreateCommand())
                {
                    viewCmd.CommandText = viewSql;
                    await viewCmd.ExecuteNonQueryAsync();
                }

                // Additional SQL Views for Reports & Analytics
                string[] ch4Views = {
                    @"CREATE OR REPLACE VIEW v_low_stock_items AS
                      SELECT i.item_code, i.item_name, c.category_name, i.unit,
                             i.quantity_on_hand, i.reorder_level, i.unit_cost,
                             CASE WHEN i.quantity_on_hand = 0 THEN 'Out of Stock'
                                  ELSE 'Low Stock' END AS stock_status
                      FROM items i
                      JOIN categories c ON c.category_id = i.category_id
                      WHERE i.status = 'Active'
                        AND i.quantity_on_hand <= i.reorder_level;",

                    @"CREATE OR REPLACE VIEW v_supplier_purchase_summary AS
                      SELECT s.supplier_id, s.supplier_name, s.contact_person, s.phone,
                             COUNT(DISTINCT si.stock_in_id) AS total_purchases,
                             COALESCE(SUM(sii.quantity), 0) AS total_units_received,
                             COALESCE(SUM(sii.quantity * sii.unit_cost), 0) AS total_cost
                      FROM suppliers s
                      LEFT JOIN stock_in si ON si.supplier_id = s.supplier_id
                      LEFT JOIN stock_in_items sii ON sii.stock_in_id = si.stock_in_id
                      GROUP BY s.supplier_id, s.supplier_name, s.contact_person, s.phone;",

                    @"CREATE OR REPLACE VIEW v_stock_movement AS
                      SELECT 'Stock-In' AS movement_type, si.reference_no,
                             si.date_received AS movement_date,
                             i.item_code, i.item_name, sii.quantity,
                             s.supplier_name AS party, u.full_name AS encoded_by
                      FROM stock_in_items sii
                      JOIN stock_in si ON si.stock_in_id = sii.stock_in_id
                      JOIN items i ON i.item_id = sii.item_id
                      JOIN suppliers s ON s.supplier_id = si.supplier_id
                      JOIN users u ON u.user_id = si.received_by
                      UNION ALL
                      SELECT 'Stock-Out', so.reference_no, so.date_issued,
                             i.item_code, i.item_name, soi.quantity,
                             so.issued_to, u.full_name
                      FROM stock_out_items soi
                      JOIN stock_out so ON so.stock_out_id = soi.stock_out_id
                      JOIN items i ON i.item_id = soi.item_id
                      JOIN users u ON u.user_id = so.issued_by;"
                };

                foreach (var vSql in ch4Views)
                {
                    try
                    {
                        await using var vCmd = dbConn.CreateCommand();
                        vCmd.CommandText = vSql;
                        await vCmd.ExecuteNonQueryAsync();
                    }
                    catch { /* View may already exist or privileges may vary */ }
                }

                // Check and seed initial data if users table is empty
                await using var checkCmd = dbConn.CreateCommand();
                checkCmd.CommandText = "SELECT COUNT(*) FROM users;";
                var userCount = Convert.ToInt64(await checkCmd.ExecuteScalarAsync());

                if (userCount == 0)
                {
                    var seedSql = @"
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
                    (3, 7, 50);";

                    await using var seedCmd = dbConn.CreateCommand();
                    seedCmd.CommandText = seedSql;
                    await seedCmd.ExecuteNonQueryAsync();
                }
            }

            return (true, $"Database `{DatabaseConfig.Database}` successfully initialized with full UM schema!");
        }
        catch (MySqlException ex)
        {
            var hint = ex.Number == 1045
                ? $"Access Denied for user '{DatabaseConfig.UserId}'. Please click 'DB Settings' and enter your correct MySQL password."
                : $"Make sure MySQL Server is running on port {DatabaseConfig.Port}.";
            return (false, $"Database initialization error: {ex.Message}\n\nHint: {hint}");
        }
        catch (Exception ex)
        {
            return (false, $"Initialization error: {ex.Message}");
        }
    }

    public static MySqlConnection CreateConnection()
    {
        return new MySqlConnection(DatabaseConfig.GetConnectionString(includeDatabase: true));
    }
}
