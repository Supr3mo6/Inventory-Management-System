using System.Data;
using ProductInventorySystem.Data;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Forms;

public class MainForm : Form
{
    private readonly ItemRepository _itemRepo;
    private readonly CategoryRepository _categoryRepo;
    private readonly SupplierRepository _supplierRepo;
    private readonly TransactionRepository _txRepo;
    private readonly UserRepository _userRepo;

    // Sidebar & Navigation
    private Panel navSidebar = null!;
    private Button btnNavDashboard = null!;
    private Button btnNavItems = null!;
    private Button btnNavStockIn = null!;
    private Button btnNavStockOut = null!;
    private Button btnNavCategories = null!;
    private Button btnNavSuppliers = null!;
    private Button btnNavUsers = null!;
    private Button currentNavButton = null!;

    // Top Header
    private Panel topAppBar = null!;
    private Label lblPageTitle = null!;
    private Label lblConnectionBadge = null!;
    private Label lblDateTime = null!;
    private System.Windows.Forms.Timer clockTimer = null!;

    // Content container & View Panels
    private Panel contentContainer = null!;
    private Panel pnlDashboardView = null!;
    private Panel pnlItemsView = null!;
    private Panel pnlStockInView = null!;
    private Panel pnlStockOutView = null!;
    private Panel pnlCategoriesView = null!;
    private Panel pnlSuppliersView = null!;
    private Panel pnlUsersView = null!;

    // Dashboard controls
    private Label lblStatItems = null!;
    private Label lblStatUnits = null!;
    private Label lblStatVal = null!;
    private Label lblStatLow = null!;
    private Label lblStatOut = null!;
    private DataGridView dgvInventoryStatus = null!;
    private TextBox txtDashSearch = null!;
    private ComboBox cmbDashCategory = null!;
    private CheckBox chkDashLowStockOnly = null!;

    // Items tab controls
    private DataGridView dgvItems = null!;
    private TextBox txtItemCode = null!;
    private TextBox txtItemName = null!;
    private TextBox txtItemDesc = null!;
    private ComboBox cmbItemCategory = null!;
    private ComboBox cmbItemUnit = null!;
    private NumericUpDown numItemCost = null!;
    private NumericUpDown numItemReorder = null!;
    private ComboBox cmbItemStatus = null!;
    private Button btnItemAdd = null!;
    private Button btnItemUpdate = null!;
    private Button btnItemDeactivate = null!;
    private Button btnItemClear = null!;
    private TextBox txtItemSearch = null!;
    private ComboBox cmbItemFilterCat = null!;
    private int _selectedItemId = 0;

    // Stock In controls
    private TextBox txtSiRef = null!;
    private ComboBox cmbSiSupplier = null!;
    private DateTimePicker dtpSiDate = null!;
    private TextBox txtSiRemarks = null!;
    private ComboBox cmbSiItem = null!;
    private NumericUpDown numSiQty = null!;
    private NumericUpDown numSiCost = null!;
    private Button btnSiAddItem = null!;
    private DataGridView dgvSiStaging = null!;
    private Button btnSiSubmit = null!;
    private Button btnSiClearCart = null!;
    private Label lblSiTotalCount = null!;
    private Label lblSiTotalCost = null!;
    private DataGridView dgvSiHistory = null!;
    private readonly List<StockInItem> _siStagingItems = new();

    // Stock Out controls
    private TextBox txtSoRef = null!;
    private TextBox txtSoIssuedTo = null!;
    private TextBox txtSoPurpose = null!;
    private DateTimePicker dtpSoDate = null!;
    private TextBox txtSoRemarks = null!;
    private ComboBox cmbSoItem = null!;
    private NumericUpDown numSoQty = null!;
    private Label lblSoAvailableStock = null!;
    private Button btnSoAddItem = null!;
    private DataGridView dgvSoStaging = null!;
    private Button btnSoSubmit = null!;
    private Button btnSoClearCart = null!;
    private Label lblSoTotalCount = null!;
    private DataGridView dgvSoHistory = null!;
    private readonly List<StockOutItem> _soStagingItems = new();

    // Categories & Suppliers controls
    private DataGridView dgvCategories = null!;
    private TextBox txtCatName = null!;
    private TextBox txtCatDesc = null!;
    private Button btnCatSave = null!;
    private Button btnCatClear = null!;
    private Button btnCatDelete = null!;
    private Label lblCatMode = null!;
    private Label lblCatCountBadge = null!;
    private TextBox txtSearchCategory = null!;
    private int _selectedCatId = 0;

    private DataGridView dgvSuppliers = null!;
    private TextBox txtSupName = null!;
    private TextBox txtSupContact = null!;
    private TextBox txtSupPhone = null!;
    private TextBox txtSupEmail = null!;
    private TextBox txtSupAddress = null!;
    private Button btnSupSave = null!;
    private Button btnSupClear = null!;
    private Button btnSupDelete = null!;
    private Label lblSupMode = null!;
    private Label lblSupCountBadge = null!;
    private TextBox txtSearchSupplier = null!;
    private int _selectedSupId = 0;

    // Users tab controls
    private DataGridView dgvUsers = null!;
    private TextBox txtUserFullName = null!;
    private TextBox txtUserUsername = null!;
    private TextBox txtUserPassword = null!;
    private ComboBox cmbUserRole = null!;
    private ComboBox cmbUserStatus = null!;
    private Button btnUserSave = null!;
    private Button btnUserToggleStatus = null!;
    private Button btnUserClear = null!;
    private Label lblUserMode = null!;
    private int _selectedUserId = 0;

    // ── Reports & Analytics ──────────────────────────────────────────────────
    private Panel pnlReportsView = null!;
    private Button btnNavReports = null!;
    private DataGridView dgvReportResults = null!;
    private Label lblReportRowCount = null!;
    private Label lblResultsTitle = null!;
    private int _selectedReportIndex = -1;

    // Chart panels
    private Panel _pnlBarChart = null!;
    private Panel _pnlDonutChart = null!;
    private Panel _pnlHBarChart = null!;

    // Chart data (loaded from DB)
    private List<(string Category, decimal Value)> _chartCategoryValues = new();
    private (int InStock, int LowStock, int OutOfStock) _chartStockStatus;
    private List<(string ItemName, int QtyIssued)> _chartTopIssued = new();

    // Report definitions: (Button tag index, Title, Category tag, SQL)
    private readonly (string Title, string Category, string Sql)[] _reportDefs = new[]
    {
        (
            "Multi-Table JOIN\nStock-In Audit",
            "JOIN Operations",
            @"SELECT si.reference_no     AS 'Reference No',
       si.date_received    AS 'Date Received',
       s.supplier_name     AS 'Supplier',
       u.full_name         AS 'Received By',
       i.item_name         AS 'Item',
       sii.quantity        AS 'Qty',
       sii.unit_cost       AS 'Unit Cost'
FROM   stock_in si
JOIN   suppliers s       ON s.supplier_id  = si.supplier_id
JOIN   users u           ON u.user_id      = si.received_by
JOIN   stock_in_items sii ON sii.stock_in_id = si.stock_in_id
JOIN   items i           ON i.item_id      = sii.item_id
ORDER  BY si.date_received DESC, i.item_name"
        ),
        (
            "LEFT JOIN\nUnissued Items",
            "JOIN Operations",
            @"SELECT i.item_code  AS 'Item Code',
       i.item_name  AS 'Item Name',
       i.quantity_on_hand AS 'Stock on Hand'
FROM   items i
LEFT JOIN stock_out_items soi ON soi.item_id = i.item_id
WHERE  soi.stock_out_item_id IS NULL
ORDER  BY i.item_code"
        ),
        (
            "Scalar Subquery\nBelow Avg Stock",
            "Subqueries",
            @"SELECT item_code         AS 'Item Code',
       item_name         AS 'Item Name',
       quantity_on_hand  AS 'Stock on Hand',
       (SELECT ROUND(AVG(quantity_on_hand),1) FROM items) AS 'System Average'
FROM   items
WHERE  quantity_on_hand < (SELECT AVG(quantity_on_hand) FROM items)
ORDER  BY quantity_on_hand ASC"
        ),
        (
            "Correlated Subquery\nIssued per Item",
            "Subqueries",
            @"SELECT i.item_code  AS 'Item Code',
       i.item_name  AS 'Item Name',
       i.unit       AS 'Unit',
       (SELECT COALESCE(SUM(soi.quantity), 0)
        FROM   stock_out_items soi
        WHERE  soi.item_id = i.item_id) AS 'Total Qty Issued'
FROM   items i
ORDER  BY `Total Qty Issued` DESC, i.item_code"
        ),
        (
            "COUNT / SUM / AVG\nValue by Category",
            "Aggregate Functions",
            @"SELECT c.category_name        AS 'Category',
       COUNT(i.item_id)          AS 'Item Count',
       SUM(i.quantity_on_hand)   AS 'Total Units',
       ROUND(AVG(i.unit_cost),2) AS 'Avg Unit Cost (₱)',
       SUM(i.quantity_on_hand * i.unit_cost) AS 'Inventory Value (₱)'
FROM   categories c
JOIN   items i ON i.category_id = c.category_id
GROUP  BY c.category_id, c.category_name
ORDER  BY `Inventory Value (₱)` DESC"
        ),
        (
            "GROUP BY + HAVING\nLow Stock Category",
            "Aggregate Functions",
            @"SELECT c.category_name             AS 'Category',
       SUM(i.quantity_on_hand)         AS 'Total Units in Stock',
       COUNT(i.item_id)                AS 'Item Count'
FROM   categories c
JOIN   items i ON i.category_id = c.category_id
GROUP  BY c.category_id, c.category_name
HAVING SUM(i.quantity_on_hand) < 50
ORDER  BY `Total Units in Stock` ASC"
        ),
        (
            "SQL View\nv_low_stock_items",
            "SQL Views",
            @"SELECT *
FROM   v_low_stock_items
ORDER  BY quantity_on_hand ASC"
        ),
        (
            "SQL View\nv_supplier_purchases",
            "SQL Views",
            @"SELECT *
FROM   v_supplier_purchase_summary
ORDER  BY total_purchases DESC"
        ),
        (
            "SQL View\nv_stock_movement",
            "SQL Views",
            @"SELECT *
FROM   v_stock_movement
ORDER  BY movement_date DESC, reference_no DESC"
        ),
        (
            "Chapter 5\nAudit Log",
            "Chapter 5",
            @"SELECT l.log_id       AS 'Log ID',
       i.item_code    AS 'Item Code',
       i.item_name    AS 'Item Name',
       l.old_quantity AS 'Old Qty',
       l.new_quantity AS 'New Qty',
       l.changed_by   AS 'Changed By',
       l.changed_at   AS 'Changed At'
FROM   inventory_audit_log l
JOIN   items i ON i.item_id = l.item_id
ORDER  BY l.log_id DESC"
        ),
        (
            "Chapter 5\nStored Functions",
            "Chapter 5",
            @"SELECT item_code AS 'Item Code',
       item_name AS 'Item Name',
       quantity_on_hand AS 'Stock on Hand',
       reorder_level AS 'Reorder Level',
       fn_stock_status(quantity_on_hand, reorder_level) AS 'Status (Function)',
       fn_item_stock_value(item_id) AS 'Stock Value (₱)'
FROM   items
WHERE  status = 'Active'
ORDER  BY item_code"
        ),
        (
            "Chapter 5\nReconciliation",
            "Chapter 5",
            @"SELECT i.item_code AS 'Item Code',
       i.item_name AS 'Item Name',
       i.quantity_on_hand AS 'Recorded Stock',
       COALESCE((SELECT SUM(quantity) FROM stock_in_items  WHERE item_id = i.item_id), 0)
     - COALESCE((SELECT SUM(quantity) FROM stock_out_items WHERE item_id = i.item_id), 0) AS 'Computed Stock'
FROM   items i
ORDER  BY i.item_code"
        ),
    };

    public MainForm()
    {
        _itemRepo = new ItemRepository();
        _categoryRepo = new CategoryRepository();
        _supplierRepo = new SupplierRepository();
        _txRepo = new TransactionRepository();
        _userRepo = new UserRepository();

        InitializeComponents();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadAllDataAsync();
    }

    private void InitializeComponents()
    {
        this.Text = "EHIVE ITSERVICES";
        this.Size = new Size(1400, 880);
        this.MinimumSize = new Size(1200, 760);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5F);
        this.BackColor = Color.FromArgb(248, 250, 252); // Professional light background
        this.WindowState = FormWindowState.Maximized; // Start maximized for better experience

        // 1. Sidebar Navigation (Left) - Enhanced
        BuildSidebar();

        // 2. Top App Bar - Enhanced
        BuildTopBar();

        // 3. Content Container (Right/Center)
        contentContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(25) // Increased padding
        };

        // Build individual views
        BuildDashboardView();
        BuildItemsView();
        BuildStockInView();
        BuildStockOutView();
        BuildCategoriesView();
        BuildSuppliersView();
        BuildReportsView();

        if (SessionManager.IsAdmin)
        {
            BuildUsersView();
            contentContainer.Controls.Add(pnlUsersView);
        }

        contentContainer.Controls.Add(pnlSuppliersView);
        contentContainer.Controls.Add(pnlCategoriesView);
        contentContainer.Controls.Add(pnlReportsView);
        contentContainer.Controls.Add(pnlStockOutView);
        contentContainer.Controls.Add(pnlStockInView);
        contentContainer.Controls.Add(pnlItemsView);
        contentContainer.Controls.Add(pnlDashboardView); // Default front

        this.Controls.Add(contentContainer);
        this.Controls.Add(topAppBar);
        this.Controls.Add(navSidebar);

        // Set default active view
        SetActiveView(pnlDashboardView, btnNavDashboard, "📊 Dashboard & Real-Time Monitoring");

        // Live Clock
        clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        clockTimer.Tick += (s, e) => lblDateTime.Text = DateTime.Now.ToString("dddd, MMM dd, yyyy  •  hh:mm:ss tt");
        clockTimer.Start();
    }

    #region Layout & Navigation

    private void BuildSidebar()
    {
        navSidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 260,
            BackColor = Color.FromArgb(15, 23, 42), // Modern Navy Slate
            Padding = new Padding(0)
        };

        // Brand Logo Header - Enhanced Modern Design
        var pnlBrand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 88,
            BackColor = Color.FromArgb(30, 41, 59), // Slightly lighter navy
            Padding = new Padding(16, 14, 16, 14)
        };

        var lblBrandIcon = new Label
        {
            Text = "⚡",
            Font = new Font("Segoe UI", 26F, FontStyle.Bold),
            ForeColor = Color.FromArgb(56, 189, 248), // Bright Cyan
            Location = new Point(16, 16),
            Size = new Size(50, 52),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var pnlBrandText = new Panel
        {
            Location = new Point(74, 16),
            Size = new Size(170, 56),
            BackColor = Color.Transparent
        };

        var lblLogo = new Label
        {
            Text = "EHIVE",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Top,
            Height = 30,
            TextAlign = ContentAlignment.BottomLeft
        };

        var lblSubLogo = new Label
        {
            Text = "IT SERVICES",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(56, 189, 248),
            Dock = DockStyle.Top,
            Height = 20,
            TextAlign = ContentAlignment.TopLeft
        };

        pnlBrandText.Controls.Add(lblSubLogo);
        pnlBrandText.Controls.Add(lblLogo);
        pnlBrand.Controls.AddRange(new Control[] { lblBrandIcon, pnlBrandText });

        // Bottom User Card & Actions - Enhanced Professional Card
        var pnlUserBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 155,
            BackColor = Color.FromArgb(30, 41, 59), // Matching header
            Padding = new Padding(16, 14, 16, 14)
        };

        var user = SessionManager.CurrentUser;
        
        // User avatar circle
        var pnlAvatar = new Panel
        {
            Size = new Size(42, 42),
            Location = new Point(16, 14),
            BackColor = Color.FromArgb(37, 99, 235) // Royal blue avatar
        };
        var lblAvatar = new Label
        {
            Text = "👤",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        pnlAvatar.Controls.Add(lblAvatar);

        var lblUserName = new Label
        {
            Text = user?.FullName ?? "Admin User",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(66, 16),
            Size = new Size(175, 22),
            UseMnemonic = false
        };

        var lblUserRole = new Label
        {
            Text = $"● {user?.Role ?? "Administrator"}",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(66, 38),
            AutoSize = true
        };

        var btnSettings = new Button
        {
            Text = "⚙  Settings",
            Location = new Point(16, 68),
            Size = new Size(105, 36),
            BackColor = Color.FromArgb(51, 65, 85),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSettings.FlatAppearance.BorderSize = 0;
        btnSettings.Click += (s, e) =>
        {
            using var settings = new ConnectionSettingsForm();
            settings.ShowDialog(this);
        };
        btnSettings.MouseEnter += (s, e) => btnSettings.BackColor = Color.FromArgb(71, 85, 105);
        btnSettings.MouseLeave += (s, e) => btnSettings.BackColor = Color.FromArgb(51, 65, 85);

        var btnLogout = new Button
        {
            Text = "🚪  Logout",
            Location = new Point(129, 68),
            Size = new Size(115, 36),
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.Click += (s, e) =>
        {
            SessionManager.CurrentUser = null;
            this.Close();
        };
        btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(185, 28, 28);
        btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.FromArgb(220, 38, 38);

        var lblFooterVersion = new Label
        {
            Text = $"● MySQL Port: {DatabaseConfig.Port}",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(18, 118),
            AutoSize = true
        };

        pnlUserBottom.Controls.AddRange(new Control[] { pnlAvatar, lblUserName, lblUserRole, btnSettings, btnLogout, lblFooterVersion });

        // Navigation Buttons Container - Enhanced Modern Style
        var pnlNavButtons = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(10, 12, 10, 12)
        };

        int navTop = 8;
        int navSpacing = 48;

        btnNavDashboard = CreateNavButton("📊  Dashboard", navTop);
        btnNavDashboard.Click += (s, e) => SetActiveView(pnlDashboardView, btnNavDashboard, "📊 Dashboard & Real-Time Monitoring");
        pnlNavButtons.Controls.Add(btnNavDashboard);
        navTop += navSpacing;

        btnNavItems = CreateNavButton("📦  Inventory Items", navTop);
        btnNavItems.Click += (s, e) => SetActiveView(pnlItemsView, btnNavItems, "📦 Inventory Items & Catalog Management");
        pnlNavButtons.Controls.Add(btnNavItems);
        navTop += navSpacing;

        btnNavStockIn = CreateNavButton("📥  Stock-In", navTop);
        btnNavStockIn.Click += (s, e) => SetActiveView(pnlStockInView, btnNavStockIn, "📥 Stock-In Transactions (Receive from Suppliers)");
        pnlNavButtons.Controls.Add(btnNavStockIn);
        navTop += navSpacing;

        btnNavStockOut = CreateNavButton("📤  Stock-Out", navTop);
        btnNavStockOut.Click += (s, e) => SetActiveView(pnlStockOutView, btnNavStockOut, "📤 Stock-Out Transactions (Issue to Recipients)");
        pnlNavButtons.Controls.Add(btnNavStockOut);
        navTop += navSpacing;

        btnNavCategories = CreateNavButton("📁  Product Categories", navTop);
        btnNavCategories.Click += (s, e) => SetActiveView(pnlCategoriesView, btnNavCategories, "📁 Product Categories Management");
        pnlNavButtons.Controls.Add(btnNavCategories);
        navTop += navSpacing;

        btnNavSuppliers = CreateNavButton("🏢  Suppliers & Vendors", navTop);
        btnNavSuppliers.Click += (s, e) => SetActiveView(pnlSuppliersView, btnNavSuppliers, "🏢 Supplier Profiles & Vendor Directory");
        pnlNavButtons.Controls.Add(btnNavSuppliers);
        navTop += navSpacing;

        btnNavReports = CreateNavButton("📋  Reports & Analytics", navTop);
        btnNavReports.Click += (s, e) => SetActiveView(pnlReportsView, btnNavReports, "📋 Chapter 4 — Advanced SQL Reports & Analytics");
        pnlNavButtons.Controls.Add(btnNavReports);
        navTop += navSpacing;

        if (SessionManager.IsAdmin)
        {
            btnNavUsers = CreateNavButton("👥  User Management", navTop);
            btnNavUsers.Click += (s, e) => SetActiveView(pnlUsersView, btnNavUsers, "👥 User Account Management (Admin Console)");
            pnlNavButtons.Controls.Add(btnNavUsers);
        }

        navSidebar.Controls.Add(pnlNavButtons);
        navSidebar.Controls.Add(pnlUserBottom);
        navSidebar.Controls.Add(pnlBrand);
    }

    private Button CreateNavButton(string text, int top)
    {
        var btn = new Button
        {
            Text = text,
            Location = new Point(10, top),
            Size = new Size(240, 44),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(148, 163, 184),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0),
            Cursor = Cursors.Hand,
            UseMnemonic = false
        };
        btn.FlatAppearance.BorderSize = 0;
        
        // Add hover effects for better UX
        btn.MouseEnter += (s, e) => {
            if (btn != currentNavButton)
            {
                btn.BackColor = Color.FromArgb(30, 41, 59);
                btn.ForeColor = Color.White;
            }
        };
        btn.MouseLeave += (s, e) => {
            if (btn != currentNavButton)
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.FromArgb(148, 163, 184);
            }
        };
        
        return btn;
    }

    private void SetActiveView(Panel targetPanel, Button targetNavBtn, string pageTitle)
    {
        // Reset all navigation button styles
        Button[] navButtons = { btnNavDashboard, btnNavItems, btnNavStockIn, btnNavStockOut, btnNavCategories, btnNavSuppliers, btnNavReports, btnNavUsers };
        foreach (var b in navButtons)
        {
            if (b == null) continue;
            b.BackColor = Color.Transparent;
            b.ForeColor = Color.FromArgb(148, 163, 184);
            b.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        // Highlight selected nav button - Modern Royal Blue accent
        currentNavButton = targetNavBtn;
        targetNavBtn.BackColor = Color.FromArgb(37, 99, 235); // Royal Blue
        targetNavBtn.ForeColor = Color.White;
        targetNavBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // Update Top Bar title
        lblPageTitle.Text = pageTitle;

        // Bring view to front
        targetPanel.BringToFront();
    }

    private void BuildTopBar()
    {
        topAppBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.White,
            Padding = new Padding(22, 10, 22, 10)
        };

        var user = SessionManager.CurrentUser;
        string userName = user?.FullName ?? "Admin";

        var pnlTitleArea = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(20, 8, 12, 6)
        };

        var lblGreeting = new Label
        {
            Text = $"Hello, {userName}!",
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.BottomLeft,
            UseMnemonic = false
        };

        lblPageTitle = new Label
        {
            Text = "Dashboard & Real-Time Monitoring",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Top,
            Height = 22,
            TextAlign = ContentAlignment.TopLeft,
            UseMnemonic = false
        };

        pnlTitleArea.Controls.Add(lblPageTitle);
        pnlTitleArea.Controls.Add(lblGreeting);

        var pnlRightHeader = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            Padding = new Padding(0, 5, 0, 0)
        };

        // Search bar pill like the Interoly reference image
        var pnlSearchPill = new Panel
        {
            Size = new Size(130, 34),
            BackColor = Color.FromArgb(243, 244, 246),
            Margin = new Padding(0, 4, 12, 0)
        };
        var lblSearchIcon = new Label
        {
            Text = "🔍 Search...",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(156, 163, 175),
            Location = new Point(10, 8),
            AutoSize = true
        };
        pnlSearchPill.Controls.Add(lblSearchIcon);

        lblDateTime = new Label
        {
            Text = DateTime.Now.ToString("ddd, MMM dd, yyyy • hh:mm tt"),
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Margin = new Padding(0, 11, 12, 0)
        };

        lblConnectionBadge = new Label
        {
            Text = $"● Port {DatabaseConfig.Port}",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(16, 185, 129),
            AutoSize = true,
            Margin = new Padding(0, 11, 10, 0)
        };

        var btnExportSql = new Button
        {
            Text = "📄 Export SQL",
            Size = new Size(146, 34),
            BackColor = Color.FromArgb(239, 246, 255),
            ForeColor = Color.FromArgb(29, 78, 216),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 4, 8, 0)
        };
        btnExportSql.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
        btnExportSql.FlatAppearance.BorderSize = 1;
        btnExportSql.Click += (s, e) => ShowSqlQueryExporterDialog();

        var btnRefresh = new Button
        {
            Text = "🔄 Refresh",
            Size = new Size(92, 34),
            BackColor = Color.FromArgb(236, 253, 245),
            ForeColor = Color.FromArgb(5, 150, 105),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 4, 0, 0)
        };
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Click += async (s, e) => await LoadAllDataAsync();

        pnlRightHeader.Controls.AddRange(new Control[] { pnlSearchPill, lblDateTime, lblConnectionBadge, btnExportSql, btnRefresh });

        topAppBar.Controls.Add(pnlTitleArea);
        topAppBar.Controls.Add(pnlRightHeader);
    }

    private void ShowSqlQueryExporterDialog(int initialSectionIndex = 0)
    {
        using var dlg = new Form
        {
            Text = "Chapter 1 – 6 SQL & Live Database INSERT Exporter — EHIVE IT SERVICES",
            Size = new Size(980, 680),
            MinimumSize = new Size(780, 540),
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.FromArgb(248, 250, 252),
            Font = new Font("Segoe UI", 9.5F)
        };

        // Header bar
        var pnlTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(22, 14, 22, 12)
        };
        var lblHeaderTitle = new Label
        {
            Text = "📄  Chapter 1 – 6 SQL Queries & Live Database INSERT Exporter",
            Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Top,
            Height = 28
        };
        var lblHeaderSub = new Label
        {
            Text = "View every SQL query (Chapters 1–6) and all live INSERT statements saved inside inventory_db, then copy or export to .sql.",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(148, 163, 184),
            Dock = DockStyle.Top,
            Height = 20
        };
        pnlTop.Controls.Add(lblHeaderSub);
        pnlTop.Controls.Add(lblHeaderTitle);

        // Filter bar
        var pnlFilter = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.White,
            Padding = new Padding(22, 11, 22, 11)
        };
        var lblSection = new Label
        {
            Text = "Chapter / SQL:",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Left,
            Width = 110,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var btnRefreshSql = new Button
        {
            Text = "🔄 Reload Live DB",
            Dock = DockStyle.Right,
            Width = 140,
            BackColor = Color.FromArgb(236, 253, 245),
            ForeColor = Color.FromArgb(5, 150, 105),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnRefreshSql.FlatAppearance.BorderColor = Color.FromArgb(167, 243, 208);
        btnRefreshSql.FlatAppearance.BorderSize = 1;

        var pnlFilterSpacer = new Panel { Dock = DockStyle.Right, Width = 10 };

        var cmbSection = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };
        foreach (var (name, _) in SqlScriptProvider.Sections)
            cmbSection.Items.Add(name);

        pnlFilter.Controls.Add(cmbSection);
        pnlFilter.Controls.Add(pnlFilterSpacer);
        pnlFilter.Controls.Add(btnRefreshSql);
        pnlFilter.Controls.Add(lblSection);

        // Description strip
        var lblDesc = new Label
        {
            Dock = DockStyle.Top,
            Height = 28,
            BackColor = Color.FromArgb(239, 246, 255),
            ForeColor = Color.FromArgb(30, 64, 175),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Padding = new Padding(22, 0, 22, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };

        // Bottom actions bar
        var pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = Color.White,
            Padding = new Padding(22, 11, 22, 11)
        };
        var lblCopyStatus = new Label
        {
            Text = "",
            ForeColor = Color.FromArgb(5, 150, 105),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Dock = DockStyle.Left,
            Width = 340,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var btnCloseDlg = new Button
        {
            Text = "Close",
            Dock = DockStyle.Right,
            Width = 95,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(51, 65, 85),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCloseDlg.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCloseDlg.Click += (s, e) => dlg.Close();

        var btnSpacer1 = new Panel { Dock = DockStyle.Right, Width = 10 };

        var btnSaveSqlFile = new Button
        {
            Text = "💾  Export .sql File",
            Dock = DockStyle.Right,
            Width = 165,
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSaveSqlFile.FlatAppearance.BorderSize = 0;

        var btnSpacer2 = new Panel { Dock = DockStyle.Right, Width = 10 };

        var btnCopySql = new Button
        {
            Text = "📋  Copy SQL",
            Dock = DockStyle.Right,
            Width = 135,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCopySql.FlatAppearance.BorderSize = 0;

        pnlBottom.Controls.Add(lblCopyStatus);
        pnlBottom.Controls.Add(btnCopySql);
        pnlBottom.Controls.Add(btnSpacer2);
        pnlBottom.Controls.Add(btnSaveSqlFile);
        pnlBottom.Controls.Add(btnSpacer1);
        pnlBottom.Controls.Add(btnCloseDlg);

        // SQL Code Viewer
        var pnlEditorHost = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22, 12, 22, 12),
            BackColor = Color.FromArgb(248, 250, 252)
        };
        var txtSqlViewer = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Both,
            WordWrap = false,
            Font = new Font("Consolas", 10F),
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.FromArgb(226, 232, 240),
            BorderStyle = BorderStyle.FixedSingle
        };
        pnlEditorHost.Controls.Add(txtSqlViewer);

        void RefreshSqlText()
        {
            dlg.UseWaitCursor = true;
            try
            {
                int idx = Math.Clamp(cmbSection.SelectedIndex, 0, SqlScriptProvider.Sections.Length - 1);
                string? activeTitle = (_selectedReportIndex >= 0 && _selectedReportIndex < _reportDefs.Length)
                    ? _reportDefs[_selectedReportIndex].Title.Replace("\n", " — ")
                    : null;
                string? activeSql = (_selectedReportIndex >= 0 && _selectedReportIndex < _reportDefs.Length)
                    ? _reportDefs[_selectedReportIndex].Sql
                    : null;

                lblDesc.Text = SqlScriptProvider.Sections[idx].Description;
                txtSqlViewer.Text = SqlScriptProvider.GetSqlForSection(idx, activeTitle, activeSql)
                    .Replace("\r\n", "\n")
                    .Replace("\n", Environment.NewLine);
                txtSqlViewer.SelectionStart = 0;
                txtSqlViewer.SelectionLength = 0;
                lblCopyStatus.Text = "";
            }
            finally
            {
                dlg.UseWaitCursor = false;
            }
        }

        cmbSection.SelectedIndexChanged += (s, e) => RefreshSqlText();
        btnRefreshSql.Click += (s, e) =>
        {
            RefreshSqlText();
            lblCopyStatus.Text = "✓ Reloaded live queries & database rows!";
        };

        btnCopySql.Click += (s, e) =>
        {
            if (string.IsNullOrEmpty(txtSqlViewer.Text)) return;
            Clipboard.SetText(txtSqlViewer.Text);
            lblCopyStatus.Text = "✓ SQL copied to clipboard!";
        };

        btnSaveSqlFile.Click += (s, e) =>
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Export SQL Script",
                Filter = "SQL Script (*.sql)|*.sql|Text File (*.txt)|*.txt",
                FileName = cmbSection.SelectedIndex switch
                {
                    1 => "inventory_db_live_inserts.sql",
                    2 => "chapter1_2_entities_and_rules.sql",
                    3 => "chapter3_schema_and_inserts.sql",
                    4 => "chapter4_crud_and_reports.sql",
                    5 => "chapter5_transactions_triggers_routines.sql",
                    6 => "chapter6_roles_tests_reconciliation.sql",
                    _ => "inventory_db_chapter1_6_complete.sql"
                }
            };
            if (sfd.ShowDialog(dlg) == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, txtSqlViewer.Text, System.Text.Encoding.UTF8);
                lblCopyStatus.Text = $"✓ Exported to {Path.GetFileName(sfd.FileName)}";
                MessageBox.Show($"SQL script exported successfully to:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };

        dlg.Controls.Add(pnlEditorHost);
        dlg.Controls.Add(lblDesc);
        dlg.Controls.Add(pnlFilter);
        dlg.Controls.Add(pnlBottom);
        dlg.Controls.Add(pnlTop);

        cmbSection.SelectedIndex = Math.Clamp(initialSectionIndex, 0, SqlScriptProvider.Sections.Length - 1);
        dlg.CancelButton = btnCloseDlg;
        dlg.ShowDialog(this);
    }

    private async Task DeleteUserAsync()
    {
        if (!SessionManager.IsAdmin)
        {
            MessageBox.Show("Access Denied: Only Administrator accounts can delete user accounts.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_selectedUserId == 0)
        {
            MessageBox.Show("Select a user to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var confirm = MessageBox.Show($"Are you sure you want to permanently delete user #{_selectedUserId}? This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        var success = await _userRepo.DeleteAsync(_selectedUserId);
        if (success)
        {
            MessageBox.Show($"User #{_selectedUserId} deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetUserFormToAddMode();
            await LoadAllDataAsync();
        }
        else
        {
            MessageBox.Show("Failed to delete user. It may be referenced by other records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    #endregion

    #region View 1: Dashboard

    private void BuildDashboardView()
    {
        pnlDashboardView = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        // 1. KPI Cards Row
        var pnlKpi = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 90,
            ColumnCount = 5,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 15)
        };
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));

        var card1 = CreateMetricCard("ACTIVE ITEMS", "0", Color.FromArgb(15, 23, 42), "📦", out lblStatItems);
        var card2 = CreateMetricCard("UNITS IN STOCK", "0", Color.FromArgb(2, 132, 199), "📈", out lblStatUnits);
        var card3 = CreateMetricCard("TOTAL VALUATION", "₱0.00", Color.FromArgb(22, 163, 74), "💰", out lblStatVal);
        var card4 = CreateMetricCard("LOW STOCK (<= Reorder)", "0", Color.FromArgb(217, 119, 6), "⚠️", out lblStatLow);
        var card5 = CreateMetricCard("OUT OF STOCK", "0", Color.FromArgb(220, 38, 38), "🚫", out lblStatOut);

        pnlKpi.Controls.AddRange(new Control[] { card1, card2, card3, card4, card5 });

        // 2. Quick Actions Toolbar (Clean FlowLayout to prevent overlapping)
        var pnlQuickActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.White,
            Padding = new Padding(15, 10, 15, 10),
            Margin = new Padding(0, 10, 0, 10),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        var lblQuickActions = new Label
        {
            Text = "Quick Actions:",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Margin = new Padding(0, 7, 10, 0)
        };

        var btnActionNewItem = CreateActionPill("➕ Add New Item", Color.FromArgb(16, 185, 129));
        btnActionNewItem.Click += (s, e) =>
        {
            SetActiveView(pnlItemsView, btnNavItems, "📦 Inventory Items & Catalog Management");
            ClearItemForm();
            txtItemName.Focus();
        };

        var btnActionStockIn = CreateActionPill("📥 Receive Goods (Stock-In)", Color.FromArgb(37, 99, 235));
        btnActionStockIn.Click += (s, e) => SetActiveView(pnlStockInView, btnNavStockIn, "📥 Stock-In Transactions (Receive from Suppliers)");

        var btnActionStockOut = CreateActionPill("📤 Issue Goods (Stock-Out)", Color.FromArgb(220, 38, 38));
        btnActionStockOut.Click += (s, e) => SetActiveView(pnlStockOutView, btnNavStockOut, "📤 Stock-Out Transactions (Issue to Recipients)");

        var btnActionViewLowStock = CreateActionPill("⚠️ Filter Low Stock", Color.FromArgb(217, 119, 6));
        btnActionViewLowStock.Click += (s, e) =>
        {
            chkDashLowStockOnly.Checked = !chkDashLowStockOnly.Checked;
        };

        pnlQuickActions.Controls.AddRange(new Control[] {
            lblQuickActions, btnActionNewItem, btnActionStockIn, btnActionStockOut, btnActionViewLowStock
        });

        // 3. Main Data Container
        var pnlTableCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(20)
        };

        // Filter / Search Toolbar (Clean FlowLayout to prevent text clipping & overlapping)
        var filterBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 6)
        };

        var lblViewHeader = new Label
        {
            Text = "Live Inventory Status",
            Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Margin = new Padding(0, 7, 25, 0)
        };

        var lblSearch = new Label
        {
            Text = "🔍 Search:",
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            Margin = new Padding(0, 8, 4, 0)
        };
        txtDashSearch = new TextBox
        {
            Width = 170,
            PlaceholderText = "Code or Name...",
            Margin = new Padding(0, 5, 20, 0)
        };
        txtDashSearch.TextChanged += async (s, e) => await LoadDashboardViewAsync();

        var lblCat = new Label
        {
            Text = "Category:",
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            Margin = new Padding(0, 8, 4, 0)
        };
        cmbDashCategory = new ComboBox
        {
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 5, 20, 0)
        };
        cmbDashCategory.SelectedIndexChanged += async (s, e) => await LoadDashboardViewAsync();

        chkDashLowStockOnly = new CheckBox
        {
            Text = "Low / Out of Stock Only",
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(217, 119, 6),
            Margin = new Padding(0, 7, 15, 0)
        };
        chkDashLowStockOnly.CheckedChanged += async (s, e) => await LoadDashboardViewAsync();

        var btnClearFilter = new Button
        {
            Text = "Reset Filter",
            Size = new Size(90, 28),
            FlatStyle = FlatStyle.System,
            Margin = new Padding(0, 4, 0, 0)
        };
        btnClearFilter.Click += (s, e) =>
        {
            txtDashSearch.Clear();
            if (cmbDashCategory.Items.Count > 0) cmbDashCategory.SelectedIndex = 0;
            chkDashLowStockOnly.Checked = false;
        };

        filterBar.Controls.AddRange(new Control[] {
            lblViewHeader, lblSearch, txtDashSearch, lblCat, cmbDashCategory, chkDashLowStockOnly, btnClearFilter
        });

        dgvInventoryStatus = CreateModernGrid();
        dgvInventoryStatus.Columns.Add("ItemCode", "Item Code");
        dgvInventoryStatus.Columns.Add("ItemName", "Item Name");
        dgvInventoryStatus.Columns.Add("CategoryName", "Category");
        dgvInventoryStatus.Columns.Add("Unit", "Unit");
        dgvInventoryStatus.Columns.Add("QuantityOnHand", "Stock on Hand");
        dgvInventoryStatus.Columns.Add("ReorderLevel", "Reorder Level");
        dgvInventoryStatus.Columns.Add("StockStatus", "Status Badge");

        pnlTableCard.Controls.Add(dgvInventoryStatus);
        pnlTableCard.Controls.Add(filterBar);

        pnlDashboardView.Controls.Add(pnlTableCard);
        pnlDashboardView.Controls.Add(pnlQuickActions);
        pnlDashboardView.Controls.Add(pnlKpi);
    }

    private Button CreateActionPill(string text, Color color)
    {
        var btn = new Button
        {
            Text = text,
            Size = new Size(185, 32),
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = color,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btn.FlatAppearance.BorderSize = 1;
        return btn;
    }

    private Panel CreateMetricCard(string title, string initialValue, Color accentColor, string icon, out Label valueLabel)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(6),
            Padding = new Padding(16, 12, 16, 12)
        };

        card.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            using var path = GetRoundedRectanglePath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8);
            g.DrawPath(borderPen, path);

            // Left accent bar (Interoly style indicator)
            using var accentBrush = new SolidBrush(accentColor);
            g.FillRectangle(accentBrush, 0, 8, 4, card.Height - 16);
        };

        var lblCardTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Top,
            Height = 18
        };

        var iconLabel = new Label
        {
            Text = icon,
            Font = new Font("Segoe UI", 16F),
            Dock = DockStyle.Right,
            Width = 36,
            TextAlign = ContentAlignment.MiddleRight
        };

        valueLabel = new Label
        {
            Text = initialValue,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = accentColor,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(iconLabel);
        card.Controls.Add(lblCardTitle);
        return card;
    }


    #endregion

    #region View 2: Items Management

    private void BuildItemsView()
    {
        pnlItemsView = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        // Editor Card on Right
        var editor = new Panel
        {
            Dock = DockStyle.Right,
            Width = 380,
            BackColor = Color.White,
            Padding = new Padding(22, 18, 22, 18),
            Margin = new Padding(15, 0, 0, 0)
        };

        var lblEditor = new Label
        {
            Text = "Product Information (Add / Edit)",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Top,
            Height = 30
        };

        int top = 42;
        int spacing = 52;
        int width = 335;

        // Item Code
        var lblCode = new Label { Text = "Item Code (e.g. ITM-001) *", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
        txtItemCode = new TextBox { Location = new Point(22, top + 18), Width = 250 };
        var btnGenCode = new Button { Text = "⚡ Gen", Location = new Point(278, top + 17), Size = new Size(58, 26), FlatStyle = FlatStyle.System };
        btnGenCode.Click += (s, e) => txtItemCode.Text = $"ITM-{Random.Shared.Next(100, 999)}";
        top += spacing;

        // Item Name
        var lblName = new Label { Text = "Item Name *", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
        txtItemName = new TextBox { Location = new Point(22, top + 18), Width = width };
        top += spacing;

        // Description
        var lblDesc = new Label { Text = "Description", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) };
        txtItemDesc = new TextBox { Location = new Point(22, top + 18), Width = width };
        top += spacing;

        // Category
        var lblCat = new Label { Text = "Category *", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
        cmbItemCategory = new ComboBox { Location = new Point(22, top + 18), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
        top += spacing;

        // Unit of Measure & Status
        var lblUnit = new Label { Text = "Unit (pc, box, ream) *", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) };
        cmbItemUnit = new ComboBox { Location = new Point(22, top + 18), Width = 160 };
        cmbItemUnit.Items.AddRange(new object[] { "pc", "box", "ream", "bottle", "pack", "roll", "set" });
        cmbItemUnit.Text = "pc";

        var lblStatus = new Label { Text = "Account Status", Location = new Point(195, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) };
        cmbItemStatus = new ComboBox { Location = new Point(195, top + 18), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbItemStatus.Items.AddRange(new object[] { "Active", "Inactive" });
        cmbItemStatus.SelectedIndex = 0;
        top += spacing;

        // Unit Cost & Reorder Level
        var lblCost = new Label { Text = "Unit Cost (₱) *", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
        numItemCost = new NumericUpDown { Location = new Point(22, top + 18), Width = 160, DecimalPlaces = 2, Maximum = 1000000m };

        var lblReorder = new Label { Text = "Reorder Level *", Location = new Point(195, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
        numItemReorder = new NumericUpDown { Location = new Point(195, top + 18), Width = 160, Maximum = 10000, Value = 10 };
        top += spacing + 15;

        // Buttons
        btnItemAdd = new Button
        {
            Text = "➕ Add New Item",
            Location = new Point(22, top),
            Size = new Size(160, 38),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnItemAdd.FlatAppearance.BorderSize = 0;
        btnItemAdd.Click += async (s, e) => await SaveItemAsync(isNew: true);

        btnItemUpdate = new Button
        {
            Text = "💾 Save Edit",
            Location = new Point(195, top),
            Size = new Size(160, 38),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Enabled = false,
            Cursor = Cursors.Hand
        };
        btnItemUpdate.FlatAppearance.BorderSize = 0;
        btnItemUpdate.Click += async (s, e) => await SaveItemAsync(isNew: false);
        top += 46;

        btnItemDeactivate = new Button
        {
            Text = "Toggle Status",
            Location = new Point(22, top),
            Size = new Size(160, 36),
            BackColor = Color.FromArgb(239, 68, 68),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Enabled = false,
            Cursor = Cursors.Hand
        };
        btnItemDeactivate.FlatAppearance.BorderSize = 0;
        btnItemDeactivate.Click += async (s, e) => await ToggleItemStatusAsync();

        btnItemClear = new Button
        {
            Text = "Reset Form",
            Location = new Point(195, top),
            Size = new Size(160, 36),
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(71, 85, 105),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnItemClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnItemClear.FlatAppearance.BorderSize = 1;
        btnItemClear.Click += (s, e) => ClearItemForm();

        editor.Controls.AddRange(new Control[] {
            lblEditor,
            lblCode, txtItemCode, btnGenCode,
            lblName, txtItemName,
            lblDesc, txtItemDesc,
            lblCat, cmbItemCategory,
            lblUnit, cmbItemUnit, lblStatus, cmbItemStatus,
            lblCost, numItemCost, lblReorder, numItemReorder,
            btnItemAdd, btnItemUpdate, btnItemDeactivate, btnItemClear
        });

        // Left Container: Search & Table
        var gridContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(20)
        };

        var searchBar = new Panel { Dock = DockStyle.Top, Height = 45 };
        var lblSearch = new Label { Text = "🔍 Filter Catalog:", Location = new Point(0, 12), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        txtItemSearch = new TextBox { Location = new Point(120, 9), Width = 220, PlaceholderText = "Search code or name..." };
        txtItemSearch.TextChanged += async (s, e) => await FilterItemsTableAsync();

        var lblFilterCat = new Label { Text = "Category:", Location = new Point(360, 12), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        cmbItemFilterCat = new ComboBox { Location = new Point(430, 9), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbItemFilterCat.SelectedIndexChanged += async (s, e) => await FilterItemsTableAsync();

        searchBar.Controls.AddRange(new Control[] { lblSearch, txtItemSearch, lblFilterCat, cmbItemFilterCat });

        dgvItems = CreateModernGrid();
        dgvItems.Columns.Add("ItemId", "ID");
        dgvItems.Columns.Add("ItemCode", "Item Code");
        dgvItems.Columns.Add("ItemName", "Item Name");
        dgvItems.Columns.Add("CategoryName", "Category");
        dgvItems.Columns.Add("Unit", "Unit");
        dgvItems.Columns.Add("UnitCost", "Unit Cost");
        dgvItems.Columns.Add("QuantityOnHand", "Stock on Hand");
        dgvItems.Columns.Add("ReorderLevel", "Reorder Level");
        dgvItems.Columns.Add("DateAdded", "Date Added");
        dgvItems.Columns.Add("Status", "Status");

        dgvItems.SelectionChanged += (s, e) => PopulateSelectedItem();

        gridContainer.Controls.Add(dgvItems);
        gridContainer.Controls.Add(searchBar);

        pnlItemsView.Controls.Add(gridContainer);
        pnlItemsView.Controls.Add(editor);
    }


    #endregion

    #region View 3: Stock-In

    private void BuildStockInView()
    {
        pnlStockInView = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 380
        };

        // Top: New Stock-In Form
        var pnlNew = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
        var lblTitle = new Label { Text = "Record Stock-In Transaction (Receive Goods from Supplier)", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Dock = DockStyle.Top, Height = 30 };

        // Reference & Supplier Header row
        var headerFlow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, FlowDirection = FlowDirection.LeftToRight };

        var pnlRef = new Panel { Width = 200, Height = 52 };
        pnlRef.Controls.Add(new Label { Text = "Reference No *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        txtSiRef = new TextBox { Location = new Point(0, 20), Width = 180, Text = $"SI-{DateTime.Now:yyyy}-{Random.Shared.Next(1000, 9999)}" };
        pnlRef.Controls.Add(txtSiRef);

        var pnlSup = new Panel { Width = 260, Height = 52 };
        pnlSup.Controls.Add(new Label { Text = "Supplier *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        cmbSiSupplier = new ComboBox { Location = new Point(0, 20), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
        pnlSup.Controls.Add(cmbSiSupplier);

        var pnlDate = new Panel { Width = 170, Height = 52 };
        pnlDate.Controls.Add(new Label { Text = "Date Received *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
        dtpSiDate = new DateTimePicker { Location = new Point(0, 20), Width = 150, Format = DateTimePickerFormat.Short };
        pnlDate.Controls.Add(dtpSiDate);

        var pnlRem = new Panel { Width = 320, Height = 52 };
        pnlRem.Controls.Add(new Label { Text = "Delivery Remarks", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
        txtSiRemarks = new TextBox { Location = new Point(0, 20), Width = 300, PlaceholderText = "Notes or invoice details..." };
        pnlRem.Controls.Add(txtSiRemarks);

        headerFlow.Controls.AddRange(new Control[] { pnlRef, pnlSup, pnlDate, pnlRem });

        // Line Item Input row
        var itemFlow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, FlowDirection = FlowDirection.LeftToRight };

        var pnlItem = new Panel { Width = 300, Height = 52 };
        pnlItem.Controls.Add(new Label { Text = "Select Item to Receive *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        cmbSiItem = new ComboBox { Location = new Point(0, 20), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbSiItem.SelectedIndexChanged += (s, e) =>
        {
            if (cmbSiItem.SelectedItem is Item itm) numSiCost.Value = itm.UnitCost;
        };
        pnlItem.Controls.Add(cmbSiItem);

        var pnlQty = new Panel { Width = 140, Height = 52 };
        pnlQty.Controls.Add(new Label { Text = "Quantity *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        numSiQty = new NumericUpDown { Location = new Point(0, 20), Width = 120, Minimum = 1, Maximum = 100000, Value = 10 };
        pnlQty.Controls.Add(numSiQty);

        var pnlCost = new Panel { Width = 160, Height = 52 };
        pnlCost.Controls.Add(new Label { Text = "Unit Cost (₱) *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        numSiCost = new NumericUpDown { Location = new Point(0, 20), Width = 140, DecimalPlaces = 2, Maximum = 1000000m, Value = 100 };
        pnlCost.Controls.Add(numSiCost);

        btnSiAddItem = new Button
        {
            Text = "➕ Add Line Item",
            Location = new Point(0, 18),
            Size = new Size(130, 32),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSiAddItem.FlatAppearance.BorderSize = 0;
        btnSiAddItem.Click += (s, e) => AddSiLineItem();
        var pnlBtn = new Panel { Width = 140, Height = 52 };
        pnlBtn.Controls.Add(btnSiAddItem);

        btnSiClearCart = new Button
        {
            Text = "Clear",
            Location = new Point(0, 18),
            Size = new Size(80, 32),
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(71, 85, 105),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSiClearCart.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSiClearCart.FlatAppearance.BorderSize = 1;
        btnSiClearCart.Click += (s, e) =>
        {
            _siStagingItems.Clear();
            dgvSiStaging.Rows.Clear();
            UpdateSiCartTotals();
        };
        var pnlClear = new Panel { Width = 105, Height = 52 };
        pnlClear.Controls.Add(btnSiClearCart);

        btnSiSubmit = new Button
        {
            Text = "💾 Save Stock-In Transaction",
            Location = new Point(0, 18),
            Size = new Size(220, 32),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSiSubmit.FlatAppearance.BorderSize = 0;
        btnSiSubmit.Click += async (s, e) => await SubmitStockInAsync();
        var pnlSubmit = new Panel { Width = 230, Height = 52 };
        pnlSubmit.Controls.Add(btnSiSubmit);

        itemFlow.Controls.AddRange(new Control[] { pnlItem, pnlQty, pnlCost, pnlBtn, pnlClear, pnlSubmit });

        // Staging Summary Ribbon
        var pnlCartSummary = new Panel { Dock = DockStyle.Bottom, Height = 35 };
        lblSiTotalCount = new Label { Text = "Line Items: 0", Location = new Point(0, 8), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
        lblSiTotalCost = new Label { Text = "Total Cost: ₱0.00", Location = new Point(200, 8), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74) };
        pnlCartSummary.Controls.Add(lblSiTotalCount);
        pnlCartSummary.Controls.Add(lblSiTotalCost);

        // Staging Grid
        dgvSiStaging = CreateModernGrid();
        dgvSiStaging.Columns.Add("ItemCode", "Item Code");
        dgvSiStaging.Columns.Add("ItemName", "Item Name");
        dgvSiStaging.Columns.Add("Quantity", "Qty Received");
        dgvSiStaging.Columns.Add("UnitCost", "Unit Cost");
        dgvSiStaging.Columns.Add("SubTotal", "Subtotal (₱)");

        pnlNew.Controls.Add(dgvSiStaging);
        pnlNew.Controls.Add(pnlCartSummary);
        pnlNew.Controls.Add(itemFlow);
        pnlNew.Controls.Add(headerFlow);
        pnlNew.Controls.Add(lblTitle);

        // Bottom: History
        var pnlHistory = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
        var lblHistTitle = new Label { Text = "Stock-In Transaction History", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Dock = DockStyle.Top, Height = 28 };
        dgvSiHistory = CreateModernGrid();
        dgvSiHistory.Columns.Add("ReferenceNo", "Reference No");
        dgvSiHistory.Columns.Add("SupplierName", "Supplier");
        dgvSiHistory.Columns.Add("ReceivedByName", "Received By");
        dgvSiHistory.Columns.Add("DateReceived", "Date Received");
        dgvSiHistory.Columns.Add("Remarks", "Remarks");

        pnlHistory.Controls.Add(dgvSiHistory);
        pnlHistory.Controls.Add(lblHistTitle);

        split.Panel1.Controls.Add(pnlNew);
        split.Panel2.Controls.Add(pnlHistory);
        pnlStockInView.Controls.Add(split);
    }

    private void AddSiLineItem()
    {
        if (cmbSiItem.SelectedItem is not Item item)
        {
            MessageBox.Show("Please select an item to add.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var line = new StockInItem
        {
            ItemId = item.ItemId,
            ItemCode = item.ItemCode,
            ItemName = item.ItemName,
            Quantity = (int)numSiQty.Value,
            UnitCost = numSiCost.Value
        };

        _siStagingItems.Add(line);
        dgvSiStaging.Rows.Add(line.ItemCode, line.ItemName, line.Quantity, $"₱{line.UnitCost:N2}", $"₱{line.SubTotal:N2}");
        UpdateSiCartTotals();
    }

    private void UpdateSiCartTotals()
    {
        int count = _siStagingItems.Sum(x => x.Quantity);
        decimal cost = _siStagingItems.Sum(x => x.SubTotal);
        lblSiTotalCount.Text = $"Total Units in Batch: {count}";
        lblSiTotalCost.Text = $"Batch Valuation: ₱{cost:N2}";
    }

    private async Task SubmitStockInAsync()
    {
        if (string.IsNullOrWhiteSpace(txtSiRef.Text))
        {
            MessageBox.Show("Please provide a Reference No.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbSiSupplier.SelectedItem is not Supplier sup)
        {
            MessageBox.Show("Please select a Supplier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_siStagingItems.Count == 0)
        {
            MessageBox.Show("Please add at least one line item to the Stock-In list.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var stockIn = new StockIn
        {
            ReferenceNo = txtSiRef.Text.Trim(),
            SupplierId = sup.SupplierId,
            ReceivedBy = SessionManager.CurrentUser?.UserId ?? 1,
            DateReceived = dtpSiDate.Value,
            Remarks = txtSiRemarks.Text.Trim(),
            Items = new List<StockInItem>(_siStagingItems)
        };

        try
        {
            await _txRepo.RecordStockInAsync(stockIn);
            MessageBox.Show($"Stock-In '{stockIn.ReferenceNo}' saved successfully!\nInventory quantities have been updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _siStagingItems.Clear();
            dgvSiStaging.Rows.Clear();
            txtSiRef.Text = $"SI-{DateTime.Now:yyyy}-{Random.Shared.Next(1000, 9999)}";
            txtSiRemarks.Clear();
            UpdateSiCartTotals();

            await LoadAllDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to record Stock-In: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }


    #endregion

    #region View 4: Stock-Out (Foolproof Issuance UX)

    private void BuildStockOutView()
    {
        pnlStockOutView = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 380
        };

        // Top: New Stock-Out Form
        var pnlNew = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
        var lblTitle = new Label { Text = "Record Stock-Out Transaction (Issue Items to Departments / Offices)", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Dock = DockStyle.Top, Height = 30 };

        // Reference & Recipient Header row
        var headerFlow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, FlowDirection = FlowDirection.LeftToRight };

        var pnlRef = new Panel { Width = 180, Height = 52 };
        pnlRef.Controls.Add(new Label { Text = "Reference No *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        txtSoRef = new TextBox { Location = new Point(0, 20), Width = 160, Text = $"SO-{DateTime.Now:yyyy}-{Random.Shared.Next(1000, 9999)}" };
        pnlRef.Controls.Add(txtSoRef);

        var pnlIssuedTo = new Panel { Width = 230, Height = 52 };
        pnlIssuedTo.Controls.Add(new Label { Text = "Issued To (Office / Person) *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        txtSoIssuedTo = new TextBox { Location = new Point(0, 20), Width = 210, PlaceholderText = "e.g. IT Department" };
        pnlIssuedTo.Controls.Add(txtSoIssuedTo);

        var pnlPurpose = new Panel { Width = 230, Height = 52 };
        pnlPurpose.Controls.Add(new Label { Text = "Purpose", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
        txtSoPurpose = new TextBox { Location = new Point(0, 20), Width = 210, PlaceholderText = "e.g. Monthly maintenance" };
        pnlPurpose.Controls.Add(txtSoPurpose);

        var pnlDate = new Panel { Width = 150, Height = 52 };
        pnlDate.Controls.Add(new Label { Text = "Date Issued *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
        dtpSoDate = new DateTimePicker { Location = new Point(0, 20), Width = 130, Format = DateTimePickerFormat.Short };
        pnlDate.Controls.Add(dtpSoDate);

        var pnlRem = new Panel { Width = 250, Height = 52 };
        pnlRem.Controls.Add(new Label { Text = "Remarks", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
        txtSoRemarks = new TextBox { Location = new Point(0, 20), Width = 230, PlaceholderText = "Notes..." };
        pnlRem.Controls.Add(txtSoRemarks);

        headerFlow.Controls.AddRange(new Control[] { pnlRef, pnlIssuedTo, pnlPurpose, pnlDate, pnlRem });

        // Line Item Input row
        var itemFlow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, FlowDirection = FlowDirection.LeftToRight };

        var pnlItem = new Panel { Width = 320, Height = 52 };
        pnlItem.Controls.Add(new Label { Text = "Select Item to Issue *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        cmbSoItem = new ComboBox { Location = new Point(0, 20), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbSoItem.SelectedIndexChanged += (s, e) => UpdateSoItemStockNotice();
        pnlItem.Controls.Add(cmbSoItem);

        var pnlQty = new Panel { Width = 210, Height = 52 };
        pnlQty.Controls.Add(new Label { Text = "Quantity *", AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        numSoQty = new NumericUpDown { Location = new Point(0, 20), Width = 80, Minimum = 1, Maximum = 100000, Value = 1 };
        pnlQty.Controls.Add(numSoQty);
        lblSoAvailableStock = new Label
        {
            Text = "Available: 0",
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = Color.FromArgb(22, 163, 74),
            Location = new Point(88, 24),
            AutoSize = true
        };
        pnlQty.Controls.Add(lblSoAvailableStock);

        btnSoAddItem = new Button
        {
            Text = "➕ Add Line Item",
            Location = new Point(0, 18),
            Size = new Size(130, 32),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSoAddItem.FlatAppearance.BorderSize = 0;
        btnSoAddItem.Click += (s, e) => AddSoLineItem();
        var pnlBtn = new Panel { Width = 140, Height = 52 };
        pnlBtn.Controls.Add(btnSoAddItem);

        btnSoClearCart = new Button
        {
            Text = "Clear",
            Location = new Point(0, 18),
            Size = new Size(80, 32),
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(71, 85, 105),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSoClearCart.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSoClearCart.FlatAppearance.BorderSize = 1;
        btnSoClearCart.Click += (s, e) =>
        {
            _soStagingItems.Clear();
            dgvSoStaging.Rows.Clear();
            lblSoTotalCount.Text = "Items in Batch: 0";
        };
        var pnlClear = new Panel { Width = 105, Height = 52 };
        pnlClear.Controls.Add(btnSoClearCart);

        btnSoSubmit = new Button
        {
            Text = "📤 Complete Stock-Out",
            Location = new Point(0, 18),
            Size = new Size(220, 32),
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSoSubmit.FlatAppearance.BorderSize = 0;
        btnSoSubmit.Click += async (s, e) => await SubmitStockOutAsync();
        var pnlSubmit = new Panel { Width = 230, Height = 52 };
        pnlSubmit.Controls.Add(btnSoSubmit);

        itemFlow.Controls.AddRange(new Control[] { pnlItem, pnlQty, pnlBtn, pnlClear, pnlSubmit });

        var pnlSoCartSummary = new Panel { Dock = DockStyle.Bottom, Height = 35 };
        lblSoTotalCount = new Label { Text = "Items in Batch: 0", Location = new Point(0, 8), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
        pnlSoCartSummary.Controls.Add(lblSoTotalCount);

        // Staging Grid
        dgvSoStaging = CreateModernGrid();
        dgvSoStaging.Columns.Add("ItemCode", "Item Code");
        dgvSoStaging.Columns.Add("ItemName", "Item Name");
        dgvSoStaging.Columns.Add("Quantity", "Qty Issued");

        pnlNew.Controls.Add(dgvSoStaging);
        pnlNew.Controls.Add(pnlSoCartSummary);
        pnlNew.Controls.Add(itemFlow);
        pnlNew.Controls.Add(headerFlow);
        pnlNew.Controls.Add(lblTitle);

        // Bottom: History
        var pnlHistory = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
        var lblHistTitle = new Label { Text = "Stock-Out Issuance History", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Dock = DockStyle.Top, Height = 28 };
        dgvSoHistory = CreateModernGrid();
        dgvSoHistory.Columns.Add("ReferenceNo", "Reference No");
        dgvSoHistory.Columns.Add("IssuedTo", "Issued To");
        dgvSoHistory.Columns.Add("Purpose", "Purpose");
        dgvSoHistory.Columns.Add("IssuedByName", "Issued By");
        dgvSoHistory.Columns.Add("DateIssued", "Date Issued");
        dgvSoHistory.Columns.Add("Remarks", "Remarks");

        pnlHistory.Controls.Add(dgvSoHistory);
        pnlHistory.Controls.Add(lblHistTitle);

        split.Panel1.Controls.Add(pnlNew);
        split.Panel2.Controls.Add(pnlHistory);
        pnlStockOutView.Controls.Add(split);
    }

    private void UpdateSoItemStockNotice()
    {
        if (cmbSoItem.SelectedItem is Item itm)
        {
            if (itm.QuantityOnHand <= 0)
            {
                lblSoAvailableStock.Text = "OUT OF STOCK";
                lblSoAvailableStock.ForeColor = Color.FromArgb(220, 38, 38);
                btnSoAddItem.Enabled = false;
            }
            else
            {
                lblSoAvailableStock.Text = $"Available: {itm.QuantityOnHand} {itm.Unit}";
                lblSoAvailableStock.ForeColor = Color.FromArgb(22, 163, 74);
                btnSoAddItem.Enabled = true;
                numSoQty.Maximum = Math.Max(1, itm.QuantityOnHand);
            }
        }
    }

    private void AddSoLineItem()
    {
        if (cmbSoItem.SelectedItem is not Item item)
        {
            MessageBox.Show("Please select an item to issue.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var qty = (int)numSoQty.Value;
        if (qty > item.QuantityOnHand)
        {
            MessageBox.Show($"Cannot issue {qty} units! Current stock on hand for '{item.ItemName}' is only {item.QuantityOnHand} {item.Unit}.", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var line = new StockOutItem
        {
            ItemId = item.ItemId,
            ItemCode = item.ItemCode,
            ItemName = item.ItemName,
            Quantity = qty
        };

        _soStagingItems.Add(line);
        dgvSoStaging.Rows.Add(line.ItemCode, line.ItemName, line.Quantity);
        lblSoTotalCount.Text = $"Total Units to Issue: {_soStagingItems.Sum(x => x.Quantity)}";
    }

    private async Task SubmitStockOutAsync()
    {
        if (string.IsNullOrWhiteSpace(txtSoRef.Text) || string.IsNullOrWhiteSpace(txtSoIssuedTo.Text))
        {
            MessageBox.Show("Please enter Reference No and Issued To recipient.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_soStagingItems.Count == 0)
        {
            MessageBox.Show("Please add at least one line item to issue.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var stockOut = new StockOut
        {
            ReferenceNo = txtSoRef.Text.Trim(),
            IssuedTo = txtSoIssuedTo.Text.Trim(),
            Purpose = txtSoPurpose.Text.Trim(),
            IssuedBy = SessionManager.CurrentUser?.UserId ?? 1,
            DateIssued = dtpSoDate.Value,
            Remarks = txtSoRemarks.Text.Trim(),
            Items = new List<StockOutItem>(_soStagingItems)
        };

        try
        {
            await _txRepo.RecordStockOutAsync(stockOut);
            MessageBox.Show($"Stock-Out '{stockOut.ReferenceNo}' recorded successfully!\nInventory deducted automatically.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _soStagingItems.Clear();
            dgvSoStaging.Rows.Clear();
            txtSoRef.Text = $"SO-{DateTime.Now:yyyy}-{Random.Shared.Next(1000, 9999)}";
            txtSoIssuedTo.Clear();
            txtSoPurpose.Clear();
            txtSoRemarks.Clear();
            lblSoTotalCount.Text = "Items in Batch: 0";

            await LoadAllDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to record Stock-Out: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }


    #endregion

    #region View 5: Product Categories Management (Dedicated Module)

    private void BuildCategoriesView()
    {
        pnlCategoriesView = new Panel 
        { 
            Dock = DockStyle.Fill, 
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(0)
        };

        // Header Section
        var catHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 74,
            BackColor = Color.White,
            Padding = new Padding(28, 14, 28, 12)
        };

        lblCatCountBadge = new Label
        {
            Text = "🏷️  Categories",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(16, 185, 129),
            BackColor = Color.FromArgb(236, 253, 245),
            Dock = DockStyle.Right,
            Width = 160,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var pnlHeaderTitles = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };

        var lblCatTitle = new Label 
        { 
            Text = "📁  Product Categories Management", 
            Font = new Font("Segoe UI", 15F, FontStyle.Bold), 
            ForeColor = Color.FromArgb(15, 23, 42), 
            Dock = DockStyle.Top,
            Height = 28
        };

        var lblCatSub = new Label
        {
            Text = "Organize, classify, and configure your inventory product lines and departments",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Top,
            Height = 20
        };

        pnlHeaderTitles.Controls.Add(lblCatSub);
        pnlHeaderTitles.Controls.Add(lblCatTitle);

        catHeader.Controls.Add(pnlHeaderTitles);
        catHeader.Controls.Add(lblCatCountBadge);

        // Body Container (holds Editor on the right and Grid on the left)
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(24, 18, 24, 24)
        };

        // Right-side Editor Card
        var editor = new Panel
        {
            Dock = DockStyle.Right,
            Width = 420,
            BackColor = Color.White,
            Padding = new Padding(24, 20, 24, 20)
        };

        lblCatMode = new Label
        {
            Text = "➕  MODE: ADD NEW CATEGORY",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(6, 95, 70),
            BackColor = Color.FromArgb(209, 250, 229),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 34
        };
        editor.Controls.Add(lblCatMode);

        int top = 56;
        int spacing = 58;
        int inputWidth = 370;

        // Category Name
        editor.Controls.Add(new Label 
        { 
            Text = "Category Name *", 
            Location = new Point(25, top), 
            AutoSize = true, 
            ForeColor = Color.FromArgb(51, 65, 85), 
            Font = new Font("Segoe UI", 9F, FontStyle.Bold) 
        });
        txtCatName = new TextBox 
        { 
            Location = new Point(25, top + 22), 
            Width = inputWidth,
            Height = 32,
            Font = new Font("Segoe UI", 10F)
        };
        editor.Controls.Add(txtCatName);
        top += spacing;

        // Description
        editor.Controls.Add(new Label 
        { 
            Text = "Description (Optional)", 
            Location = new Point(25, top), 
            AutoSize = true, 
            ForeColor = Color.FromArgb(71, 85, 105), 
            Font = new Font("Segoe UI", 9F, FontStyle.Bold) 
        });
        txtCatDesc = new TextBox 
        { 
            Location = new Point(25, top + 22), 
            Width = inputWidth,
            Height = 75,
            Multiline = true,
            Font = new Font("Segoe UI", 9.5F)
        };
        editor.Controls.Add(txtCatDesc);
        top += 105;

        // Action Buttons
        btnCatSave = new Button
        {
            Text = "💾  Save Category",
            Location = new Point(25, top),
            Size = new Size(180, 40),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCatSave.FlatAppearance.BorderSize = 0;
        btnCatSave.Click += async (s, e) => await SaveCategoryAsync();

        btnCatClear = new Button
        {
            Text = "+  New Category",
            Location = new Point(215, top),
            Size = new Size(180, 40),
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(51, 65, 85),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCatClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCatClear.FlatAppearance.BorderSize = 1;
        btnCatClear.Click += (s, e) => ResetCategoryFormToAddMode();

        editor.Controls.Add(btnCatSave);
        editor.Controls.Add(btnCatClear);

        top += 48;
        btnCatDelete = new Button
        {
            Text = "🗑  Delete Category",
            Location = new Point(25, top),
            Size = new Size(370, 38),
            BackColor = Color.FromArgb(254, 242, 242),
            ForeColor = Color.FromArgb(220, 38, 38),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Visible = false
        };
        btnCatDelete.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        btnCatDelete.FlatAppearance.BorderSize = 1;
        btnCatDelete.Click += async (s, e) => await DeleteCategoryAsync();
        editor.Controls.Add(btnCatDelete);

        // Left Container (Search bar + Grid)
        var gridContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(20, 16, 20, 20),
            Margin = new Padding(0, 0, 16, 0)
        };

        var pnlGridSearch = new Panel
        {
            Dock = DockStyle.Top,
            Height = 44,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 10)
        };
        var lblSearchIcon = new Label
        {
            Text = "🔍",
            Dock = DockStyle.Left,
            Width = 28,
            Font = new Font("Segoe UI", 10F),
            TextAlign = ContentAlignment.MiddleCenter
        };
        txtSearchCategory = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            PlaceholderText = "Type to search categories by name or description..."
        };
        txtSearchCategory.TextChanged += (s, e) => FilterCategoriesGrid();

        pnlGridSearch.Controls.Add(txtSearchCategory);
        pnlGridSearch.Controls.Add(lblSearchIcon);

        dgvCategories = CreateModernGrid();
        dgvCategories.Dock = DockStyle.Fill;
        var colCatId = dgvCategories.Columns[dgvCategories.Columns.Add("CategoryId", "ID")];
        colCatId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colCatId.Width = 60;
        colCatId.MinimumWidth = 60;

        var colCatName = dgvCategories.Columns[dgvCategories.Columns.Add("CategoryName", "Category Name")];
        colCatName.FillWeight = 35;
        colCatName.MinimumWidth = 160;

        var colCatDesc = dgvCategories.Columns[dgvCategories.Columns.Add("Description", "Description")];
        colCatDesc.FillWeight = 65;
        colCatDesc.MinimumWidth = 220;
        
        dgvCategories.CellClick += (s, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCategories.Rows.Count) return;
            var r = dgvCategories.Rows[e.RowIndex];
            if (r.Cells["CategoryId"].Value == null) return;
            _selectedCatId = Convert.ToInt32(r.Cells["CategoryId"].Value);
            txtCatName.Text = r.Cells["CategoryName"].Value?.ToString() ?? "";
            txtCatDesc.Text = r.Cells["Description"].Value?.ToString() ?? "";

            lblCatMode.Text = $"✏️  MODE: EDIT CATEGORY (ID: {_selectedCatId})";
            lblCatMode.ForeColor = Color.FromArgb(37, 99, 235);
            lblCatMode.BackColor = Color.FromArgb(239, 246, 255);
            btnCatSave.Text = "💾  Update Category";
            btnCatSave.BackColor = Color.FromArgb(37, 99, 235);
            btnCatDelete.Visible = true;
        };

        gridContainer.Controls.Add(dgvCategories);
        gridContainer.Controls.Add(pnlGridSearch);

        // Add to body panel
        pnlBody.Controls.Add(gridContainer);
        pnlBody.Controls.Add(editor);

        pnlCategoriesView.Controls.Add(pnlBody);
        pnlCategoriesView.Controls.Add(catHeader);
    }

    private void FilterCategoriesGrid()
    {
        string q = txtSearchCategory.Text.Trim().ToLowerInvariant();
        foreach (DataGridViewRow row in dgvCategories.Rows)
        {
            if (string.IsNullOrEmpty(q))
            {
                row.Visible = true;
                continue;
            }
            string name = row.Cells["CategoryName"].Value?.ToString()?.ToLowerInvariant() ?? "";
            string desc = row.Cells["Description"].Value?.ToString()?.ToLowerInvariant() ?? "";
            row.Visible = name.Contains(q) || desc.Contains(q);
        }
    }

    #endregion

    #region View 6: Suppliers & Vendors Directory (Dedicated Module)

    private void BuildSuppliersView()
    {
        pnlSuppliersView = new Panel 
        { 
            Dock = DockStyle.Fill, 
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(0)
        };

        // Header Section
        var supHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 74,
            BackColor = Color.White,
            Padding = new Padding(28, 14, 28, 12)
        };

        var btnOpenAdvanced = new Button
        {
            Text = "🚀  Open Full Vendor Management Center",
            Dock = DockStyle.Right,
            Width = 320,
            BackColor = Color.FromArgb(99, 102, 241),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnOpenAdvanced.FlatAppearance.BorderSize = 0;
        btnOpenAdvanced.Click += (s, e) =>
        {
            var supplierForm = new SupplierManagementForm();
            supplierForm.ShowDialog(this);
            _ = LoadAllDataAsync();
        };

        lblSupCountBadge = new Label
        {
            Text = "🏢  Suppliers",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(99, 102, 241),
            BackColor = Color.FromArgb(238, 242, 255),
            Dock = DockStyle.Right,
            Width = 150,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var pnlHeaderTitles = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };

        var lblSupTitle = new Label 
        { 
            Text = "🏢  Supplier & Vendor Directory", 
            Font = new Font("Segoe UI", 15F, FontStyle.Bold), 
            ForeColor = Color.FromArgb(15, 23, 42), 
            Dock = DockStyle.Top,
            Height = 28,
            UseMnemonic = false
        };

        var lblSupSub = new Label
        {
            Text = "Manage supply chain partners, vendor contacts, and procurement channels",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Top,
            Height = 20
        };

        pnlHeaderTitles.Controls.Add(lblSupSub);
        pnlHeaderTitles.Controls.Add(lblSupTitle);

        supHeader.Controls.Add(pnlHeaderTitles);
        supHeader.Controls.Add(lblSupCountBadge);
        supHeader.Controls.Add(btnOpenAdvanced);

        // Body Container (holds Editor on the right and Grid on the left)
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(24, 18, 24, 24)
        };

        // Right-side Editor Card
        var editor = new Panel
        {
            Dock = DockStyle.Right,
            Width = 440,
            BackColor = Color.White,
            Padding = new Padding(24, 20, 24, 20)
        };

        lblSupMode = new Label
        {
            Text = "➕  MODE: ADD NEW SUPPLIER / VENDOR",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(6, 95, 70),
            BackColor = Color.FromArgb(209, 250, 229),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 34
        };
        editor.Controls.Add(lblSupMode);

        int top = 56;
        int spacing = 56;
        int inputWidth = 390;

        // Supplier Name
        editor.Controls.Add(new Label 
        { 
            Text = "Supplier / Company Name *", 
            Location = new Point(25, top), 
            AutoSize = true, 
            ForeColor = Color.FromArgb(51, 65, 85), 
            Font = new Font("Segoe UI", 9F, FontStyle.Bold) 
        });
        txtSupName = new TextBox 
        { 
            Location = new Point(25, top + 22), 
            Width = inputWidth,
            Height = 32,
            Font = new Font("Segoe UI", 10F)
        };
        editor.Controls.Add(txtSupName);
        top += spacing;

        // Contact Person
        editor.Controls.Add(new Label 
        { 
            Text = "Contact Person", 
            Location = new Point(25, top), 
            AutoSize = true, 
            ForeColor = Color.FromArgb(71, 85, 105), 
            Font = new Font("Segoe UI", 9F, FontStyle.Bold) 
        });
        txtSupContact = new TextBox 
        { 
            Location = new Point(25, top + 22), 
            Width = inputWidth,
            Height = 32,
            Font = new Font("Segoe UI", 10F)
        };
        editor.Controls.Add(txtSupContact);
        top += spacing;

        // Phone & Email in 2 columns
        editor.Controls.Add(new Label 
        { 
            Text = "Phone Number", 
            Location = new Point(25, top), 
            AutoSize = true, 
            ForeColor = Color.FromArgb(71, 85, 105), 
            Font = new Font("Segoe UI", 9F) 
        });
        txtSupPhone = new TextBox 
        { 
            Location = new Point(25, top + 22), 
            Width = 185,
            Height = 32,
            Font = new Font("Segoe UI", 10F)
        };
        editor.Controls.Add(txtSupPhone);

        editor.Controls.Add(new Label 
        { 
            Text = "Email Address", 
            Location = new Point(225, top), 
            AutoSize = true, 
            ForeColor = Color.FromArgb(71, 85, 105), 
            Font = new Font("Segoe UI", 9F) 
        });
        txtSupEmail = new TextBox 
        { 
            Location = new Point(225, top + 22), 
            Width = 190,
            Height = 32,
            Font = new Font("Segoe UI", 10F)
        };
        editor.Controls.Add(txtSupEmail);
        top += spacing;

        // Address
        editor.Controls.Add(new Label 
        { 
            Text = "Office / Warehouse Address", 
            Location = new Point(25, top), 
            AutoSize = true, 
            ForeColor = Color.FromArgb(71, 85, 105), 
            Font = new Font("Segoe UI", 9F, FontStyle.Bold) 
        });
        txtSupAddress = new TextBox 
        { 
            Location = new Point(25, top + 22), 
            Width = inputWidth,
            Height = 65,
            Multiline = true,
            Font = new Font("Segoe UI", 9.5F)
        };
        editor.Controls.Add(txtSupAddress);
        top += 95;

        // Action buttons
        btnSupSave = new Button
        {
            Text = "💾  Save Supplier",
            Location = new Point(25, top),
            Size = new Size(190, 40),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSupSave.FlatAppearance.BorderSize = 0;
        btnSupSave.Click += async (s, e) => await SaveSupplierAsync();

        btnSupClear = new Button
        {
            Text = "+  New Supplier",
            Location = new Point(225, top),
            Size = new Size(190, 40),
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(51, 65, 85),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSupClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSupClear.FlatAppearance.BorderSize = 1;
        btnSupClear.Click += (s, e) => ResetSupplierFormToAddMode();

        editor.Controls.Add(btnSupSave);
        editor.Controls.Add(btnSupClear);

        top += 48;
        btnSupDelete = new Button
        {
            Text = "🗑  Delete Supplier",
            Location = new Point(25, top),
            Size = new Size(390, 38),
            BackColor = Color.FromArgb(254, 242, 242),
            ForeColor = Color.FromArgb(220, 38, 38),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Visible = false
        };
        btnSupDelete.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        btnSupDelete.FlatAppearance.BorderSize = 1;
        btnSupDelete.Click += async (s, e) => await DeleteSupplierAsync();
        editor.Controls.Add(btnSupDelete);

        // Grid Container
        var gridContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(20, 16, 20, 20),
            Margin = new Padding(0, 0, 16, 0)
        };

        var pnlGridSearch = new Panel
        {
            Dock = DockStyle.Top,
            Height = 44,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 10)
        };
        var lblSearchIcon = new Label
        {
            Text = "🔍",
            Dock = DockStyle.Left,
            Width = 28,
            Font = new Font("Segoe UI", 10F),
            TextAlign = ContentAlignment.MiddleCenter
        };
        txtSearchSupplier = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            PlaceholderText = "Type to search suppliers by name, contact, phone, email, or address..."
        };
        txtSearchSupplier.TextChanged += (s, e) => FilterSuppliersGrid();

        pnlGridSearch.Controls.Add(txtSearchSupplier);
        pnlGridSearch.Controls.Add(lblSearchIcon);

        dgvSuppliers = CreateModernGrid();
        dgvSuppliers.Dock = DockStyle.Fill;
        var colSupId = dgvSuppliers.Columns[dgvSuppliers.Columns.Add("SupplierId", "ID")];
        colSupId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colSupId.Width = 55;
        colSupId.MinimumWidth = 55;

        var colSupName = dgvSuppliers.Columns[dgvSuppliers.Columns.Add("SupplierName", "Supplier Name")];
        colSupName.FillWeight = 25;
        colSupName.MinimumWidth = 140;

        var colSupContact = dgvSuppliers.Columns[dgvSuppliers.Columns.Add("ContactPerson", "Contact Person")];
        colSupContact.FillWeight = 19;
        colSupContact.MinimumWidth = 130;

        var colSupPhone = dgvSuppliers.Columns[dgvSuppliers.Columns.Add("Phone", "Phone")];
        colSupPhone.FillWeight = 14;
        colSupPhone.MinimumWidth = 100;

        var colSupEmail = dgvSuppliers.Columns[dgvSuppliers.Columns.Add("Email", "Email")];
        colSupEmail.FillWeight = 26;
        colSupEmail.MinimumWidth = 165;

        var colSupAddress = dgvSuppliers.Columns[dgvSuppliers.Columns.Add("Address", "Address")];
        colSupAddress.FillWeight = 16;
        colSupAddress.MinimumWidth = 100;
        
        dgvSuppliers.CellClick += (s, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSuppliers.Rows.Count) return;
            var r = dgvSuppliers.Rows[e.RowIndex];
            if (r.Cells["SupplierId"].Value == null) return;
            _selectedSupId = Convert.ToInt32(r.Cells["SupplierId"].Value);
            txtSupName.Text = r.Cells["SupplierName"].Value?.ToString() ?? "";
            txtSupContact.Text = r.Cells["ContactPerson"].Value?.ToString() ?? "";
            txtSupPhone.Text = r.Cells["Phone"].Value?.ToString() ?? "";
            txtSupEmail.Text = r.Cells["Email"].Value?.ToString() ?? "";
            txtSupAddress.Text = r.Cells["Address"].Value?.ToString() ?? "";

            lblSupMode.Text = $"✏️  MODE: EDIT SUPPLIER (ID: {_selectedSupId})";
            lblSupMode.ForeColor = Color.FromArgb(37, 99, 235);
            lblSupMode.BackColor = Color.FromArgb(239, 246, 255);
            btnSupSave.Text = "💾  Update Supplier";
            btnSupSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSupDelete.Visible = true;
        };

        gridContainer.Controls.Add(dgvSuppliers);
        gridContainer.Controls.Add(pnlGridSearch);

        // Add to body panel
        pnlBody.Controls.Add(gridContainer);
        pnlBody.Controls.Add(editor);

        pnlSuppliersView.Controls.Add(pnlBody);
        pnlSuppliersView.Controls.Add(supHeader);
    }

    private void FilterSuppliersGrid()
    {
        string q = txtSearchSupplier.Text.Trim().ToLowerInvariant();
        foreach (DataGridViewRow row in dgvSuppliers.Rows)
        {
            if (string.IsNullOrEmpty(q))
            {
                row.Visible = true;
                continue;
            }
            string name = row.Cells["SupplierName"].Value?.ToString()?.ToLowerInvariant() ?? "";
            string contact = row.Cells["ContactPerson"].Value?.ToString()?.ToLowerInvariant() ?? "";
            string phone = row.Cells["Phone"].Value?.ToString()?.ToLowerInvariant() ?? "";
            string email = row.Cells["Email"].Value?.ToString()?.ToLowerInvariant() ?? "";
            string addr = row.Cells["Address"].Value?.ToString()?.ToLowerInvariant() ?? "";
            row.Visible = name.Contains(q) || contact.Contains(q) || phone.Contains(q) || email.Contains(q) || addr.Contains(q);
        }
    }

    private void ResetSupplierFormToAddMode()
    {
        _selectedSupId = 0;
        txtSupName.Clear();
        txtSupContact.Clear();
        txtSupPhone.Clear();
        txtSupEmail.Clear();
        txtSupAddress.Clear();
        dgvSuppliers.ClearSelection();
        lblSupMode.Text = "➕  ADD NEW SUPPLIER / VENDOR";
        lblSupMode.ForeColor = Color.FromArgb(6, 95, 70);
        lblSupMode.BackColor = Color.FromArgb(209, 250, 229);
        btnSupSave.Text = "💾  Save Supplier";
        btnSupSave.BackColor = Color.FromArgb(16, 185, 129);
        if (btnSupDelete != null) btnSupDelete.Visible = false;
    }

    private void ResetCategoryFormToAddMode()
    {
        _selectedCatId = 0;
        txtCatName.Clear();
        txtCatDesc.Clear();
        dgvCategories.ClearSelection();
        lblCatMode.Text = "➕  ADD NEW CATEGORY";
        lblCatMode.ForeColor = Color.FromArgb(6, 95, 70);
        lblCatMode.BackColor = Color.FromArgb(209, 250, 229);
        btnCatSave.Text = "💾  Save Category";
        btnCatSave.BackColor = Color.FromArgb(16, 185, 129);
        if (btnCatDelete != null) btnCatDelete.Visible = false;
    }

    private async Task SaveCategoryAsync()
    {
        var name = txtCatName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Please enter a category name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool isNew = _selectedCatId == 0;
        var cat = new Category { CategoryId = _selectedCatId, CategoryName = name, Description = txtCatDesc.Text.Trim() };
        if (isNew) await _categoryRepo.AddAsync(cat);
        else await _categoryRepo.UpdateAsync(cat);

        ResetCategoryFormToAddMode();
        await LoadAllDataAsync();
        MessageBox.Show($"Category '{name}' {(isNew ? "added" : "updated")} successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task DeleteCategoryAsync()
    {
        if (_selectedCatId == 0) return;
        var confirm = MessageBox.Show($"Are you sure you want to delete category '{txtCatName.Text}'?\n\nNote: If any inventory items belong to this category, deletion will be blocked to protect catalog integrity.", "Confirm Category Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            await _categoryRepo.DeleteAsync(_selectedCatId);
            ResetCategoryFormToAddMode();
            await LoadAllDataAsync();
            MessageBox.Show("Category deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unable to delete category. It may be linked to existing inventory items or transactions.\n\nDetails: {ex.Message}", "Constraint Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task SaveSupplierAsync()
    {
        var name = txtSupName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Please enter supplier name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool isNew = _selectedSupId == 0;
        var sup = new Supplier
        {
            SupplierId = _selectedSupId,
            SupplierName = name,
            ContactPerson = txtSupContact.Text.Trim(),
            Phone = txtSupPhone.Text.Trim(),
            Email = txtSupEmail.Text.Trim(),
            Address = txtSupAddress.Text.Trim()
        };

        if (isNew) await _supplierRepo.AddAsync(sup);
        else await _supplierRepo.UpdateAsync(sup);

        ResetSupplierFormToAddMode();
        await LoadAllDataAsync();
        MessageBox.Show($"Supplier '{name}' {(isNew ? "added" : "updated")} successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task DeleteSupplierAsync()
    {
        if (_selectedSupId == 0) return;
        var confirm = MessageBox.Show($"Are you sure you want to delete supplier '{txtSupName.Text}'?\n\nNote: If this supplier is linked to existing stock-in purchase transactions, deletion will be prevented to protect audit history.", "Confirm Supplier Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            await _supplierRepo.DeleteAsync(_selectedSupId);
            ResetSupplierFormToAddMode();
            await LoadAllDataAsync();
            MessageBox.Show("Supplier removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unable to delete supplier. It is referenced by stock-in transactions or purchase records.\n\nDetails: {ex.Message}", "Constraint Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #endregion

    #region View 7: Reports & Analytics

    /// <summary>
    /// Reports & Analytics panel.
    /// Demonstrates JOIN, Subquery, Aggregate, and SQL View queries
    /// with a modern card-selector UI and live SQL preview pane.
    /// </summary>
    private void BuildReportsView()
    {
        pnlReportsView = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(241, 245, 249) };

        // ── Top Section Header ────────────────────────────────────────────────
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.White,
            Padding = new Padding(20, 12, 20, 12)
        };

        var lblTitle = new Label
        {
            Text = "Inventory Analytics Report",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(20, 10),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblSubtitle = new Label
        {
            Text = "Inventory analytics dashboard with charts — click any report card below to view detailed data.",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(22, 38),
            AutoSize = true,
            UseMnemonic = false
        };

        pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSubtitle });

        // ── Report Card Selector Row (Image 2 style) ──────────────────────────
        var pnlCards = new Panel
        {
            Dock = DockStyle.Top,
            Height = 138,
            BackColor = Color.FromArgb(241, 245, 249),
            AutoScroll = true,
            Padding = new Padding(10, 4, 10, 4)
        };

        var cardScroll = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Transparent,
            Padding = new Padding(4, 4, 12, 4)
        };
        pnlCards.Controls.Add(cardScroll);

        for (int idx = 0; idx < _reportDefs.Length; idx++)
        {
            var (_, category, _) = _reportDefs[idx];
            var style = GetCardStyle(idx);
            int capturedIdx = idx;

            var card = new Button
            {
                Size = new Size(215, 108),
                Margin = new Padding(0, 2, 14, 6),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = idx
            };
            card.FlatAppearance.BorderSize = 0;

            bool isHovered = false;
            card.MouseEnter += (s, e) => { isHovered = true; card.Invalidate(); };
            card.MouseLeave += (s, e) => { isHovered = false; card.Invalidate(); };

            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                int w = card.Width;
                int h = card.Height;
                bool isSelected = (_selectedReportIndex == capturedIdx);

                // Rounded card container (Image 2 style)
                using (var path = GetRoundedRectanglePath(new Rectangle(1, 1, w - 3, h - 3), 10))
                {
                    using var bgBrush = new SolidBrush(isSelected ? Color.FromArgb(248, 250, 252) : Color.White);
                    g.FillPath(bgBrush, path);

                    Color borderColor = isSelected 
                        ? Color.FromArgb(37, 99, 235) 
                        : (isHovered ? Color.FromArgb(147, 197, 253) : Color.FromArgb(226, 232, 240));
                    float penWidth = isSelected ? 2f : 1f;
                    using var pen = new Pen(borderColor, penWidth);
                    g.DrawPath(pen, path);
                }

                // 1. Top row: Category tag & circular icon badge (Image 2 style)
                using (var catFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                using (var catBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
                {
                    g.DrawString(category.ToUpperInvariant(), catFont, catBrush, 14, 13);
                }

                // Top-right soft circular icon badge
                int badgeSize = 26;
                int badgeX = w - badgeSize - 12;
                int badgeY = 9;
                using (var badgeBrush = new SolidBrush(style.PillBg))
                {
                    g.FillEllipse(badgeBrush, badgeX, badgeY, badgeSize, badgeSize);
                }
                using (var iconFont = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var iconBrush = new SolidBrush(style.PillFg))
                {
                    var sfIcon = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(style.IconGlyph, iconFont, iconBrush, new RectangleF(badgeX, badgeY, badgeSize, badgeSize), sfIcon);
                }

                // 2. Middle row: Clean bold Title
                using (var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold))
                using (var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
                {
                    g.DrawString(style.DisplayTitle, titleFont, titleBrush, new RectangleF(14, 35, w - 28, 24));
                }

                // 3. Bottom row: Modern Status / Metric Pill (Image 2 style)
                using (var pillFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                {
                    var sz = g.MeasureString(style.PillText, pillFont);
                    int pillW = (int)sz.Width + 16;
                    int pillH = 22;
                    int pillX = 14;
                    int pillY = h - 31;

                    using (var pillPath = GetRoundedRectanglePath(new Rectangle(pillX, pillY, pillW, pillH), 6))
                    using (var pillBgBrush = new SolidBrush(style.PillBg))
                    {
                        g.FillPath(pillBgBrush, pillPath);
                    }
                    using (var pillFgBrush = new SolidBrush(style.PillFg))
                    {
                        g.DrawString(style.PillText, pillFont, pillFgBrush, pillX + 8, pillY + 3);
                    }
                }
            };

            card.Click += (s, e) => RunReport(capturedIdx);

            cardScroll.Controls.Add(card);
        }

        // ── Charts Dashboard Panel ────────────────────────────────────────────
        var pnlCharts = new Panel
        {
            Dock = DockStyle.Top,
            Height = 280,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10, 8, 10, 8)
        };

        // Chart 1: Inventory Value by Category (Bar Chart)
        _pnlBarChart = new Panel
        {
            Location = new Point(14, 8),
            Size = new Size(360, 260),
            BackColor = Color.Transparent,
            Padding = new Padding(8)
        };
        _pnlBarChart.Paint += PaintBarChart;
        pnlCharts.Controls.Add(_pnlBarChart);

        // Chart 2: Stock Status Distribution (Donut Chart)
        _pnlDonutChart = new Panel
        {
            Location = new Point(386, 8),
            Size = new Size(300, 260),
            BackColor = Color.Transparent,
            Padding = new Padding(8)
        };
        _pnlDonutChart.Paint += PaintDonutChart;
        pnlCharts.Controls.Add(_pnlDonutChart);

        // Chart 3: Top Items by Quantity Issued (Horizontal Bar)
        _pnlHBarChart = new Panel
        {
            Location = new Point(698, 8),
            Size = new Size(360, 260),
            BackColor = Color.Transparent,
            Padding = new Padding(8)
        };
        _pnlHBarChart.Paint += PaintHBarChart;
        pnlCharts.Controls.Add(_pnlHBarChart);

        // Make charts resize on form resize
        pnlCharts.Resize += (s, e) =>
        {
            int gap = 12, pad = 14;
            int usable = pnlCharts.ClientSize.Width - pad * 2 - gap * 2;
            int w1 = (int)(usable * 0.36);
            int w2 = (int)(usable * 0.28);
            int w3 = usable - w1 - w2;
            int h = pnlCharts.ClientSize.Height - 16;
            _pnlBarChart.SetBounds(pad, 8, w1, h);
            _pnlDonutChart.SetBounds(pad + w1 + gap, 8, w2, h);
            _pnlHBarChart.SetBounds(pad + w1 + gap + w2 + gap, 8, w3, h);
        };

        // ── Results Pane ──────────────────────────────────────────────────────
        var pnlResultsPane = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16, 10, 16, 10)
        };

        var pnlResultsHeader = new Panel { Dock = DockStyle.Top, Height = 36 };
        lblResultsTitle = new Label
        {
            Text = "Query Results",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Left,
            AutoSize = true,
            Padding = new Padding(0, 7, 0, 0)
        };
        lblReportRowCount = new Label
        {
            Text = "Select a report card above to view data.",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Right,
            AutoSize = true,
            Padding = new Padding(0, 9, 12, 0)
        };
        var btnViewReportSql = new Button
        {
            Text = "📄 View / Export SQL",
            Dock = DockStyle.Right,
            Width = 148,
            BackColor = Color.FromArgb(239, 246, 255),
            ForeColor = Color.FromArgb(29, 78, 216),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnViewReportSql.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
        btnViewReportSql.FlatAppearance.BorderSize = 1;
        btnViewReportSql.Click += (s, e) => ShowSqlQueryExporterDialog(_selectedReportIndex >= 9 ? 5 : 4);

        pnlResultsHeader.Controls.Add(lblResultsTitle);
        pnlResultsHeader.Controls.Add(lblReportRowCount);
        pnlResultsHeader.Controls.Add(btnViewReportSql);

        dgvReportResults = CreateModernGrid();
        pnlResultsPane.Controls.Add(dgvReportResults);
        pnlResultsPane.Controls.Add(pnlResultsHeader);

        // ── Compose the full view ─────────────────────────────────────────────
        pnlReportsView.Controls.Add(pnlResultsPane);
        pnlReportsView.Controls.Add(pnlCharts);
        pnlReportsView.Controls.Add(pnlCards);
        pnlReportsView.Controls.Add(pnlHeader);
    }

    private void RunReport(int index)
    {
        if (index < 0 || index >= _reportDefs.Length) return;
        _selectedReportIndex = index;
        var (title, category, sql) = _reportDefs[index];
        var style = GetCardStyle(index);

        // Highlight active card & refresh all cards
        var cardScroll = pnlReportsView.Controls.OfType<Panel>()
            .SelectMany(p => p.Controls.OfType<FlowLayoutPanel>())
            .FirstOrDefault();
        if (cardScroll != null)
        {
            foreach (Control c in cardScroll.Controls) c.Invalidate();
        }

        // Execute query
        try
        {
            if (lblResultsTitle != null)
                lblResultsTitle.Text = $"Query Results — {style.DisplayTitle} ({category})";

            lblReportRowCount.Text = "Running...";
            lblReportRowCount.ForeColor = Color.FromArgb(100, 116, 139);

            var dt = ExecuteReportQuery(sql);
            dgvReportResults.DataSource = dt;

            // Style status column if present
            if (dt.Columns.Contains("stock_status") || dt.Columns.Contains("Status"))
                ApplyStatusRowColors(dt);

            int rows = dt.Rows.Count;
            lblReportRowCount.Text = $"{rows} row{(rows == 1 ? "" : "s")} returned";
            lblReportRowCount.ForeColor = rows > 0 ? Color.FromArgb(5, 122, 85) : Color.FromArgb(100, 116, 139);
        }
        catch (Exception ex)
        {
            dgvReportResults.DataSource = null;
            dgvReportResults.Rows.Clear();
            dgvReportResults.Columns.Clear();
            lblReportRowCount.Text = "Query error — see message.";
            lblReportRowCount.ForeColor = Color.FromArgb(220, 38, 38);
            MessageBox.Show($"Could not run the report:\n\n{ex.Message}",
                "Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static (string DisplayTitle, string PillText, string IconGlyph, Color PillBg, Color PillFg) GetCardStyle(int index) => index switch
    {
        0 => ("Stock-In Audit", "⚡ Multi-Table JOIN", "⇄", Color.FromArgb(239, 246, 255), Color.FromArgb(37, 99, 235)),
        1 => ("Unissued Items", "📦 Zero Issued", "↳", Color.FromArgb(254, 243, 199), Color.FromArgb(217, 119, 6)),
        2 => ("Below Avg Stock", "⚠️ Below Average", "↓", Color.FromArgb(254, 226, 226), Color.FromArgb(220, 38, 38)),
        3 => ("Issued per Item", "↗ Correlated", "↳", Color.FromArgb(243, 232, 255), Color.FromArgb(147, 51, 234)),
        4 => ("Value by Category", "💰 Valuation Sum", "∑", Color.FromArgb(236, 253, 245), Color.FromArgb(5, 150, 105)),
        5 => ("Low Stock Category", "🔍 HAVING < 50", "∑", Color.FromArgb(254, 243, 199), Color.FromArgb(217, 119, 6)),
        6 => ("Low Stock Items", "● SQL View", "👁", Color.FromArgb(254, 226, 226), Color.FromArgb(220, 38, 38)),
        7 => ("Supplier Purchases", "● SQL View", "🏢", Color.FromArgb(236, 253, 245), Color.FromArgb(5, 150, 105)),
        8 => ("Stock Movement", "● SQL View", "🔄", Color.FromArgb(239, 246, 255), Color.FromArgb(37, 99, 235)),
        9 => ("Audit Log (Ch.5)", "🛡 Trigger Audit", "📝", Color.FromArgb(243, 232, 255), Color.FromArgb(147, 51, 234)),
        10 => ("Functions (Ch.5)", "⚙ fn_stock / value", "ƒ", Color.FromArgb(236, 253, 245), Color.FromArgb(5, 150, 105)),
        _ => ("Reconcile (Ch.5)", "✓ Recorded=Computed", "⚖", Color.FromArgb(254, 243, 199), Color.FromArgb(217, 119, 6))
    };

    private static System.Drawing.Drawing2D.GraphicsPath GetRoundedRectanglePath(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        if (diameter > bounds.Width) diameter = bounds.Width;
        if (diameter > bounds.Height) diameter = bounds.Height;
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static System.Data.DataTable ExecuteReportQuery(string sql)
    {
        // Reuse the DatabaseHelper connection pattern from the project
        using var conn = DatabaseHelper.CreateConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        using var adapter = new MySqlConnector.MySqlDataAdapter(cmd);
        var dt = new System.Data.DataTable();
        adapter.Fill(dt);
        return dt;
    }

    private void ApplyStatusRowColors(System.Data.DataTable dt)
    {
        // Not applicable directly on DataTable-bound DGV without CellFormatting; skip for now
    }

    /// <summary>Load chart data from database for the analytics dashboard.</summary>
    private void LoadChartData()
    {
        try
        {
            using var conn = DatabaseHelper.CreateConnection();
            conn.Open();

            // 1. Inventory Value by Category
            _chartCategoryValues.Clear();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT c.category_name, 
                    SUM(i.quantity_on_hand * i.unit_cost) AS val
                    FROM categories c 
                    JOIN items i ON i.category_id = c.category_id
                    GROUP BY c.category_id, c.category_name
                    ORDER BY val DESC";
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                    _chartCategoryValues.Add((rdr.GetString(0), rdr.GetDecimal(1)));
            }

            // 2. Stock Status Distribution
            int inStock = 0, low = 0, outS = 0;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT 
                    SUM(CASE WHEN quantity_on_hand > reorder_level THEN 1 ELSE 0 END) AS in_stock,
                    SUM(CASE WHEN quantity_on_hand <= reorder_level AND quantity_on_hand > 0 THEN 1 ELSE 0 END) AS low,
                    SUM(CASE WHEN quantity_on_hand = 0 THEN 1 ELSE 0 END) AS out_stock
                    FROM items WHERE status='Active'";
                using var rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    inStock = rdr.IsDBNull(0) ? 0 : rdr.GetInt32(0);
                    low = rdr.IsDBNull(1) ? 0 : rdr.GetInt32(1);
                    outS = rdr.IsDBNull(2) ? 0 : rdr.GetInt32(2);
                }
            }
            _chartStockStatus = (inStock, low, outS);

            // 3. Top 5 Items by Quantity Issued
            _chartTopIssued.Clear();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT i.item_name, COALESCE(SUM(soi.quantity), 0) AS total
                    FROM items i
                    LEFT JOIN stock_out_items soi ON soi.item_id = i.item_id
                    GROUP BY i.item_id, i.item_name
                    HAVING total > 0
                    ORDER BY total DESC
                    LIMIT 5";
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                    _chartTopIssued.Add((rdr.GetString(0), rdr.GetInt32(1)));
            }
        }
        catch
        {
            // Charts degrade gracefully — keep empty data
        }

        _pnlBarChart?.Invalidate();
        _pnlDonutChart?.Invalidate();
        _pnlHBarChart?.Invalidate();
    }

    // ── BAR CHART: Inventory Value by Category ────────────────────────────
    private void PaintBarChart(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        var panel = (Panel)sender!;
        int w = panel.ClientSize.Width, h = panel.ClientSize.Height;

        // Rounded card container (Image 2 style)
        using (var cardPath = GetRoundedRectanglePath(new Rectangle(0, 0, w - 1, h - 1), 10))
        {
            g.FillPath(Brushes.White, cardPath);
            using var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            g.DrawPath(borderPen, cardPath);
        }

        // Title
        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        g.DrawString("Inventory Value by Category", titleFont, titleBrush, 14, 12);

        if (_chartCategoryValues.Count == 0)
        {
            using var noData = new Font("Segoe UI", 9F);
            g.DrawString("No data available", noData, Brushes.Gray, 12, h / 2);
            return;
        }

        int topMargin = 58, bottomMargin = 40, leftMargin = 55, rightMargin = 20;
        int chartW = w - leftMargin - rightMargin;
        int chartH = h - topMargin - bottomMargin;

        decimal rawMax = _chartCategoryValues.Max(x => x.Value);
        if (rawMax <= 0) rawMax = 1;
        // Give 30% headroom so the top value label never overlaps the title or card border
        decimal maxVal = rawMax * 1.30m;

        int barCount = _chartCategoryValues.Count;
        int barGap = 12;
        int barWidth = Math.Max(10, (chartW - barGap * (barCount + 1)) / barCount);

        Color[] barColors = { Color.FromArgb(37, 99, 235), Color.FromArgb(16, 185, 129),
            Color.FromArgb(245, 158, 11), Color.FromArgb(139, 92, 246), Color.FromArgb(236, 72, 153) };

        // Y-axis grid lines
        using var gridPen = new Pen(Color.FromArgb(230, 230, 230), 1);
        using var axisFont = new Font("Segoe UI", 7.5F);
        using var axisBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
        for (int i = 0; i <= 4; i++)
        {
            int y = topMargin + chartH - (int)(chartH * i / 4.0);
            g.DrawLine(gridPen, leftMargin, y, leftMargin + chartW, y);
            decimal val = maxVal * i / 4;
            string label = val >= 1000 ? $"₱{val / 1000:N0}k" : $"₱{val:N0}";
            var sz = g.MeasureString(label, axisFont);
            g.DrawString(label, axisFont, axisBrush, leftMargin - sz.Width - 4, y - sz.Height / 2);
        }

        // Bars
        using var valFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        using var catFont = new Font("Segoe UI", 7.5F);
        for (int i = 0; i < barCount; i++)
        {
            var (cat, val) = _chartCategoryValues[i];
            int barH = (int)(chartH * (double)(val / maxVal));
            int x = leftMargin + barGap + i * (barWidth + barGap);
            int y = topMargin + chartH - barH;

            using var brush = new SolidBrush(barColors[i % barColors.Length]);
            g.FillRectangle(brush, x, y, barWidth, barH);

            // Value on top
            string valStr = val >= 1000 ? $"₱{val / 1000:N1}k" : $"₱{val:N0}";
            var vsz = g.MeasureString(valStr, valFont);
            g.DrawString(valStr, valFont, titleBrush, x + barWidth / 2 - vsz.Width / 2, y - vsz.Height - 2);

            // Category label below
            string shortCat = cat.Length > 12 ? cat[..12] + "…" : cat;
            var csz = g.MeasureString(shortCat, catFont);
            g.DrawString(shortCat, catFont, axisBrush, x + barWidth / 2 - csz.Width / 2, topMargin + chartH + 6);
        }
    }

    // ── DONUT CHART: Stock Status Distribution ────────────────────────────
    private void PaintDonutChart(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        var panel = (Panel)sender!;
        int w = panel.ClientSize.Width, h = panel.ClientSize.Height;

        // Rounded card container (Image 2 style)
        using (var cardPath = GetRoundedRectanglePath(new Rectangle(0, 0, w - 1, h - 1), 10))
        {
            g.FillPath(Brushes.White, cardPath);
            using var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            g.DrawPath(borderPen, cardPath);
        }

        // Title
        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        g.DrawString("Stock Status Distribution", titleFont, titleBrush, 14, 12);

        int total = _chartStockStatus.InStock + _chartStockStatus.LowStock + _chartStockStatus.OutOfStock;
        if (total == 0)
        {
            using var noData = new Font("Segoe UI", 9F);
            g.DrawString("No data", noData, Brushes.Gray, 12, h / 2);
            return;
        }

        int donutSize = Math.Min(w - 40, h - 90);
        donutSize = Math.Max(donutSize, 80);
        int cx = w / 2, cy = 46 + donutSize / 2;
        var rect = new Rectangle(cx - donutSize / 2, cy - donutSize / 2, donutSize, donutSize);

        Color cInStock = Color.FromArgb(16, 185, 129);    // Green
        Color cLowStock = Color.FromArgb(245, 158, 11);   // Amber
        Color cOutStock = Color.FromArgb(239, 68, 68);    // Red

        float angIn = 360f * _chartStockStatus.InStock / total;
        float angLow = 360f * _chartStockStatus.LowStock / total;
        float angOut = 360f * _chartStockStatus.OutOfStock / total;

        float startAngle = -90;
        if (angIn > 0) { using var b = new SolidBrush(cInStock); g.FillPie(b, rect, startAngle, angIn); startAngle += angIn; }
        if (angLow > 0) { using var b = new SolidBrush(cLowStock); g.FillPie(b, rect, startAngle, angLow); startAngle += angLow; }
        if (angOut > 0) { using var b = new SolidBrush(cOutStock); g.FillPie(b, rect, startAngle, angOut); }

        // Inner circle (donut hole)
        int hole = (int)(donutSize * 0.55);
        var holeRect = new Rectangle(cx - hole / 2, cy - hole / 2, hole, hole);
        g.FillEllipse(Brushes.White, holeRect);

        // Center percentage text
        int pct = (int)(100.0 * _chartStockStatus.InStock / total);
        using var pctFont = new Font("Segoe UI", 18F, FontStyle.Bold);
        string pctStr = $"{pct}%";
        var pctSz = g.MeasureString(pctStr, pctFont);
        g.DrawString(pctStr, pctFont, new SolidBrush(cInStock), cx - pctSz.Width / 2, cy - pctSz.Height / 2 - 6);

        using var subFont = new Font("Segoe UI", 7.5F);
        string subStr = "In Stock";
        var subSz = g.MeasureString(subStr, subFont);
        g.DrawString(subStr, subFont, Brushes.Gray, cx - subSz.Width / 2, cy + pctSz.Height / 2 - 10);

        // Legend below donut
        int ly = cy + donutSize / 2 + 10;
        using var legFont = new Font("Segoe UI", 8F);
        var items = new[] { ($"In Stock ({_chartStockStatus.InStock})", cInStock),
                            ($"Low Stock ({_chartStockStatus.LowStock})", cLowStock),
                            ($"Out of Stock ({_chartStockStatus.OutOfStock})", cOutStock) };
        int lx = 14;
        foreach (var (label, color) in items)
        {
            using var lb = new SolidBrush(color);
            g.FillRectangle(lb, lx, ly + 2, 10, 10);
            g.DrawString(label, legFont, titleBrush, lx + 14, ly);
            lx += (int)g.MeasureString(label, legFont).Width + 22;
        }
    }

    // ── HORIZONTAL BAR CHART: Top Items by Quantity Issued ────────────────
    private void PaintHBarChart(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        var panel = (Panel)sender!;
        int w = panel.ClientSize.Width, h = panel.ClientSize.Height;

        // Rounded card container (Image 2 style)
        using (var cardPath = GetRoundedRectanglePath(new Rectangle(0, 0, w - 1, h - 1), 10))
        {
            g.FillPath(Brushes.White, cardPath);
            using var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            g.DrawPath(borderPen, cardPath);
        }

        // Title
        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        g.DrawString("Top Items by Qty Issued", titleFont, titleBrush, 14, 12);

        if (_chartTopIssued.Count == 0)
        {
            using var noData = new Font("Segoe UI", 9F);
            g.DrawString("No items issued yet", noData, Brushes.Gray, 12, h / 2);
            return;
        }

        int topM = 40, bottomM = 16, leftM = 130, rightM = 50;
        int chartW = w - leftM - rightM;
        int chartH = h - topM - bottomM;
        int barCount = _chartTopIssued.Count;
        int barGap = 8;
        int barHeight = Math.Max(10, (chartH - barGap * (barCount + 1)) / barCount);

        int maxVal = _chartTopIssued.Max(x => x.QtyIssued);
        if (maxVal <= 0) maxVal = 1;

        Color[] colors = { Color.FromArgb(37, 99, 235), Color.FromArgb(16, 185, 129),
            Color.FromArgb(245, 158, 11), Color.FromArgb(139, 92, 246), Color.FromArgb(236, 72, 153) };

        using var nameFont = new Font("Segoe UI", 8F);
        using var valFont = new Font("Segoe UI", 8F, FontStyle.Bold);
        using var axisBrush = new SolidBrush(Color.FromArgb(100, 116, 139));

        for (int i = 0; i < barCount; i++)
        {
            var (name, qty) = _chartTopIssued[i];
            int barW = (int)(chartW * (double)qty / maxVal);
            int y = topM + barGap + i * (barHeight + barGap);

            using var brush = new SolidBrush(colors[i % colors.Length]);
            g.FillRectangle(brush, leftM, y, barW, barHeight);

            // Item name label (left of bar)
            string shortName = name.Length > 18 ? name[..18] + "…" : name;
            var nsz = g.MeasureString(shortName, nameFont);
            g.DrawString(shortName, nameFont, titleBrush, leftM - nsz.Width - 6, y + barHeight / 2 - nsz.Height / 2);

            // Quantity value (right of bar)
            string qStr = qty.ToString();
            g.DrawString(qStr, valFont, titleBrush, leftM + barW + 6, y + barHeight / 2 - 7);
        }
    }


    #endregion

    #region View 6: User Accounts (Admin Only)
    private void BuildUsersView()
    {
        pnlUsersView = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var editor = new Panel
        {
            Dock = DockStyle.Right,
            Width = 370,
            BackColor = Color.White,
            Padding = new Padding(22, 18, 22, 18),
            Margin = new Padding(15, 0, 0, 0)
        };

        var lblTitle = new Label
        {
            Text = "User Account Management",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Top,
            Height = 24
        };

        var lblSub = new Label
        {
            Text = "Create new staff accounts or edit existing users.",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Top,
            Height = 20
        };

        lblUserMode = new Label
        {
            Text = "➕ MODE: ADD NEW STAFF / USER ACCOUNT",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(6, 95, 70),
            BackColor = Color.FromArgb(209, 250, 229),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 28
        };

        var topContainer = new Panel { Dock = DockStyle.Top, Height = 76 };
        topContainer.Controls.Add(lblUserMode);
        topContainer.Controls.Add(lblSub);
        topContainer.Controls.Add(lblTitle);
        editor.Controls.Add(topContainer);

        int top = 86;
        int spacing = 52;
        int width = 320;

        editor.Controls.Add(new Label { Text = "Full Name *", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        txtUserFullName = new TextBox { Location = new Point(22, top + 18), Width = width };
        editor.Controls.Add(txtUserFullName);
        top += spacing;

        editor.Controls.Add(new Label { Text = "Username *", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        txtUserUsername = new TextBox { Location = new Point(22, top + 18), Width = width };
        editor.Controls.Add(txtUserUsername);
        top += spacing;

        editor.Controls.Add(new Label { Text = "Password (leave blank to keep current)", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
        txtUserPassword = new TextBox { Location = new Point(22, top + 18), Width = width, UseSystemPasswordChar = true };
        editor.Controls.Add(txtUserPassword);
        top += spacing;

        editor.Controls.Add(new Label { Text = "Role *", Location = new Point(22, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
        cmbUserRole = new ComboBox { Location = new Point(22, top + 18), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbUserRole.Items.AddRange(new object[] { "Admin", "Staff" });
        cmbUserRole.SelectedIndex = 1;
        editor.Controls.Add(cmbUserRole);

        editor.Controls.Add(new Label { Text = "Account Status *", Location = new Point(185, top), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
        cmbUserStatus = new ComboBox { Location = new Point(185, top + 18), Width = 157, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbUserStatus.Items.AddRange(new object[] { "Active", "Inactive" });
        cmbUserStatus.SelectedIndex = 0;
        editor.Controls.Add(cmbUserStatus);
        top += spacing + 15;

        btnUserSave = new Button
        {
            Text = "➕ Create Staff Account",
            Location = new Point(22, top),
            Size = new Size(160, 36),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnUserSave.FlatAppearance.BorderSize = 0;
        btnUserSave.Click += async (s, e) => await SaveUserAsync();

        var btnUserNew = new Button
        {
            Text = "➕ New Staff",
            Location = new Point(190, top),
            Size = new Size(152, 36),
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnUserNew.FlatAppearance.BorderSize = 0;
        btnUserNew.Click += (s, e) => ResetUserFormToAddMode();

        top += 44;

        btnUserToggleStatus = new Button
        {
            Text = "🔄 Toggle Inactive",
            Location = new Point(22, top),
            Size = new Size(160, 32),
            BackColor = Color.FromArgb(217, 119, 6),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnUserToggleStatus.FlatAppearance.BorderSize = 0;
        btnUserToggleStatus.Click += async (s, e) => await ToggleUserStatusAsync();

        var btnUserDelete = new Button
        {
            Text = "❌ Delete Account",
            Location = new Point(22, top),
            Size = new Size(160, 32),
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnUserDelete.FlatAppearance.BorderSize = 0;
        btnUserDelete.Click += async (s, e) => await DeleteUserAsync();


        btnUserClear = new Button
        {
            Text = "🧹 Reset Form",
            Location = new Point(190, top),
            Size = new Size(152, 32),
            FlatStyle = FlatStyle.System
        };
        btnUserClear.Click += (s, e) => ResetUserFormToAddMode();

        editor.Controls.AddRange(new Control[] { btnUserSave, btnUserNew, btnUserToggleStatus, btnUserDelete, btnUserClear });

        bool isAdmin = SessionManager.IsAdmin;
        txtUserFullName.ReadOnly = !isAdmin;
        txtUserUsername.ReadOnly = !isAdmin;
        txtUserPassword.ReadOnly = !isAdmin;
        cmbUserRole.Enabled = isAdmin;
        cmbUserStatus.Enabled = isAdmin;
        btnUserSave.Enabled = isAdmin;
        btnUserNew.Enabled = isAdmin;
        btnUserToggleStatus.Enabled = isAdmin;
        btnUserClear.Enabled = isAdmin;

        if (!isAdmin)
        {
            lblSub.Text = "🔒 View-Only Mode: Only Admin accounts can add, edit, or update users.";
            lblSub.ForeColor = Color.FromArgb(220, 38, 38);
            lblUserMode.Text = "🔒 READ-ONLY: ONLY ADMIN CAN ADD & UPDATE ACCOUNTS";
            lblUserMode.ForeColor = Color.FromArgb(185, 28, 28);
            lblUserMode.BackColor = Color.FromArgb(254, 226, 226);
            btnUserSave.Text = "🔒 Admin Only";
            btnUserSave.BackColor = Color.FromArgb(226, 232, 240);
            btnUserSave.ForeColor = Color.FromArgb(148, 163, 184);
            btnUserNew.BackColor = Color.FromArgb(226, 232, 240);
            btnUserNew.ForeColor = Color.FromArgb(148, 163, 184);
            btnUserToggleStatus.BackColor = Color.FromArgb(226, 232, 240);
            btnUserToggleStatus.ForeColor = Color.FromArgb(148, 163, 184);
        }

        var gridContainer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
        dgvUsers = CreateModernGrid();
        dgvUsers.Columns.Add("UserId", "ID");
        dgvUsers.Columns.Add("FullName", "Full Name");
        dgvUsers.Columns.Add("Username", "Username");
        dgvUsers.Columns.Add("Role", "Role");
        dgvUsers.Columns.Add("Status", "Status");

        dgvUsers.CellClick += (s, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvUsers.Rows.Count) return;
            var r = dgvUsers.Rows[e.RowIndex];
            if (r.Cells["UserId"].Value == null) return;
            _selectedUserId = Convert.ToInt32(r.Cells["UserId"].Value);
            txtUserFullName.Text = r.Cells["FullName"].Value?.ToString() ?? "";
            txtUserUsername.Text = r.Cells["Username"].Value?.ToString() ?? "";
            cmbUserRole.SelectedItem = r.Cells["Role"].Value?.ToString() ?? "Staff";
            cmbUserStatus.SelectedItem = r.Cells["Status"].Value?.ToString() ?? "Active";
            txtUserPassword.Clear();

            bool admin = SessionManager.IsAdmin;
            if (admin)
            {
                lblUserMode.Text = $"✏️ MODE: EDITING USER #{_selectedUserId} ({txtUserUsername.Text})";
                lblUserMode.ForeColor = Color.FromArgb(29, 78, 216);
                lblUserMode.BackColor = Color.FromArgb(239, 246, 255);
                btnUserSave.Enabled = true;
                btnUserSave.Text = "💾 Update Account";
                btnUserSave.BackColor = Color.FromArgb(37, 99, 235);
                btnUserSave.ForeColor = Color.White;
            }
            else
            {
                lblUserMode.Text = $"🔒 VIEWING USER #{_selectedUserId} (READ-ONLY: ONLY ADMIN CAN EDIT)";
                lblUserMode.ForeColor = Color.FromArgb(185, 28, 28);
                lblUserMode.BackColor = Color.FromArgb(254, 226, 226);
                btnUserSave.Enabled = false;
                btnUserSave.Text = "🔒 Admin Only";
                btnUserSave.BackColor = Color.FromArgb(226, 232, 240);
                btnUserSave.ForeColor = Color.FromArgb(148, 163, 184);
            }
        };

        gridContainer.Controls.Add(dgvUsers);
        pnlUsersView.Controls.Add(gridContainer);
        pnlUsersView.Controls.Add(editor);
    }

    private void ResetUserFormToAddMode()
    {
        _selectedUserId = 0;
        txtUserFullName?.Clear();
        txtUserUsername?.Clear();
        txtUserPassword?.Clear();
        if (cmbUserRole != null && cmbUserRole.Items.Count > 1) cmbUserRole.SelectedIndex = 1;
        if (cmbUserStatus != null && cmbUserStatus.Items.Count > 0) cmbUserStatus.SelectedIndex = 0;
        dgvUsers?.ClearSelection();

        bool isAdmin = SessionManager.IsAdmin;
        if (lblUserMode != null)
        {
            if (isAdmin)
            {
                lblUserMode.Text = "➕ MODE: ADD NEW STAFF / USER ACCOUNT";
                lblUserMode.ForeColor = Color.FromArgb(6, 95, 70);
                lblUserMode.BackColor = Color.FromArgb(209, 250, 229);
            }
            else
            {
                lblUserMode.Text = "🔒 READ-ONLY: ONLY ADMIN CAN ADD & UPDATE ACCOUNTS";
                lblUserMode.ForeColor = Color.FromArgb(185, 28, 28);
                lblUserMode.BackColor = Color.FromArgb(254, 226, 226);
            }
        }
        if (btnUserSave != null)
        {
            if (isAdmin)
            {
                btnUserSave.Enabled = true;
                btnUserSave.Text = "➕ Create Staff Account";
                btnUserSave.BackColor = Color.FromArgb(16, 185, 129);
                btnUserSave.ForeColor = Color.White;
            }
            else
            {
                btnUserSave.Enabled = false;
                btnUserSave.Text = "🔒 Admin Only";
                btnUserSave.BackColor = Color.FromArgb(226, 232, 240);
                btnUserSave.ForeColor = Color.FromArgb(148, 163, 184);
            }
        }
    }

    private async Task SaveUserAsync()
    {
        if (!SessionManager.IsAdmin)
        {
            MessageBox.Show("Access Denied: Only Administrator accounts can add and update user accounts.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var fullName = txtUserFullName.Text.Trim();
        var username = txtUserUsername.Text.Trim();
        var pass = txtUserPassword.Text;

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username))
        {
            MessageBox.Show("Please enter Full Name and Username.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_selectedUserId == 0 && string.IsNullOrWhiteSpace(pass))
        {
            MessageBox.Show("Password is required for new users.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (await _userRepo.UsernameExistsAsync(username, _selectedUserId == 0 ? null : _selectedUserId))
        {
            MessageBox.Show($"Username '{username}' is already in use.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var user = new User
        {
            UserId = _selectedUserId,
            FullName = fullName,
            Username = username,
            Role = cmbUserRole.SelectedItem?.ToString() ?? "Staff",
            Status = cmbUserStatus.SelectedItem?.ToString() ?? "Active"
        };

        if (_selectedUserId == 0)
        {
            await _userRepo.AddAsync(user, pass);
            MessageBox.Show($"User '{user.FullName}' created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            await _userRepo.UpdateAsync(user, string.IsNullOrWhiteSpace(pass) ? null : pass);
            MessageBox.Show($"User '{user.FullName}' updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        ResetUserFormToAddMode();
        await LoadAllDataAsync();
    }

    private async Task ToggleUserStatusAsync()
    {
        if (!SessionManager.IsAdmin)
        {
            MessageBox.Show("Access Denied: Only Administrator accounts can change user account status.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_selectedUserId == 0) return;
        var cur = cmbUserStatus.SelectedItem?.ToString() ?? "Active";
        var next = cur == "Active" ? "Inactive" : "Active";

        var confirm = MessageBox.Show($"User accounts are deactivated instead of deleted.\n\nChange status to '{next}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm == DialogResult.Yes)
        {
            var allUsers = await _userRepo.GetAllAsync();
            var targetUser = allUsers.FirstOrDefault(u => u.UserId == _selectedUserId);
            if (targetUser != null)
            {
                targetUser.Status = next;
                await _userRepo.UpdateAsync(targetUser);
            }
            ResetUserFormToAddMode();
            await LoadAllDataAsync();
        }
    }


    #endregion

    #region Data Loading & Helper Methods

    private async Task LoadAllDataAsync()
    {
        try
        {
            // 1. Dashboard statistics
            var stats = await _txRepo.GetDashboardStatsAsync();
            lblStatItems.Text = stats.TotalItems.ToString();
            lblStatUnits.Text = stats.TotalUnits.ToString("N0");
            lblStatVal.Text = $"₱{stats.TotalVal:N2}";
            lblStatLow.Text = stats.LowStock.ToString();
            lblStatOut.Text = stats.OutOfStock.ToString();

            // 2. Categories
            var categories = await _categoryRepo.GetAllAsync();
            cmbItemCategory.DataSource = new List<Category>(categories);
            cmbItemCategory.DisplayMember = "CategoryName";
            cmbItemCategory.ValueMember = "CategoryId";

            cmbDashCategory.Items.Clear();
            cmbDashCategory.Items.Add("All Categories");
            foreach (var c in categories) cmbDashCategory.Items.Add(c.CategoryName);
            cmbDashCategory.SelectedIndex = 0;

            cmbItemFilterCat.Items.Clear();
            cmbItemFilterCat.Items.Add("All Categories");
            foreach (var c in categories) cmbItemFilterCat.Items.Add(c.CategoryName);
            cmbItemFilterCat.SelectedIndex = 0;

            dgvCategories.Rows.Clear();
            foreach (var c in categories) dgvCategories.Rows.Add(c.CategoryId, c.CategoryName, c.Description);
            if (lblCatCountBadge != null) lblCatCountBadge.Text = $"🏷️  {categories.Count} Categories";

            // 3. Suppliers
            var suppliers = await _supplierRepo.GetAllAsync();
            cmbSiSupplier.DataSource = new List<Supplier>(suppliers);
            cmbSiSupplier.DisplayMember = "SupplierName";
            cmbSiSupplier.ValueMember = "SupplierId";

            dgvSuppliers.Rows.Clear();
            foreach (var s in suppliers) dgvSuppliers.Rows.Add(s.SupplierId, s.SupplierName, s.ContactPerson, s.Phone, s.Email, s.Address);
            if (lblSupCountBadge != null) lblSupCountBadge.Text = $"🏢  {suppliers.Count} Partners";

            // 4. Items
            await FilterItemsTableAsync();

            // Populate combo for Stock In / Out (Active only)
            var allItems = await _itemRepo.GetAllAsync(includeInactive: false);
            cmbSiItem.DataSource = new List<Item>(allItems);
            cmbSiItem.DisplayMember = "ItemName";
            cmbSiItem.ValueMember = "ItemId";

            cmbSoItem.DataSource = new List<Item>(allItems);
            cmbSoItem.DisplayMember = "ItemName";
            cmbSoItem.ValueMember = "ItemId";
            UpdateSoItemStockNotice();

            // 5. Transaction Histories
            var siHistory = await _txRepo.GetStockInHistoryAsync();
            dgvSiHistory.Rows.Clear();
            foreach (var si in siHistory) dgvSiHistory.Rows.Add(si.ReferenceNo, si.SupplierName, si.ReceivedByName, si.DateReceived.ToString("yyyy-MM-dd"), si.Remarks);

            var soHistory = await _txRepo.GetStockOutHistoryAsync();
            dgvSoHistory.Rows.Clear();
            foreach (var so in soHistory) dgvSoHistory.Rows.Add(so.ReferenceNo, so.IssuedTo, so.Purpose, so.IssuedByName, so.DateIssued.ToString("yyyy-MM-dd"), so.Remarks);

            // 6. Users (Staff / Admin Accounts)
            if (dgvUsers != null)
            {
                var users = await _userRepo.GetAllAsync();
                dgvUsers.Rows.Clear();
                foreach (var u in users) dgvUsers.Rows.Add(u.UserId, u.FullName, u.Username, u.Role, u.Status);
            }

            // 7. Dashboard View & Analytics Charts
            await LoadDashboardViewAsync();
            LoadChartData();

            // Keep Category, Supplier, and User forms cleanly in Add Mode by default
            ResetCategoryFormToAddMode();
            ResetSupplierFormToAddMode();
            ResetUserFormToAddMode();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load data: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task FilterItemsTableAsync()
    {
        try
        {
            var search = txtItemSearch?.Text.Trim();
            var cat = cmbItemFilterCat?.SelectedItem?.ToString();

            int? catId = null;
            if (cmbItemFilterCat?.SelectedIndex > 0 && cmbItemCategory.DataSource is List<Category> cats)
            {
                var match = cats.FirstOrDefault(c => c.CategoryName == cat);
                if (match != null) catId = match.CategoryId;
            }

            var items = await _itemRepo.GetAllAsync(search, catId, lowStockOnly: false, includeInactive: true);
            dgvItems.Rows.Clear();
            foreach (var i in items)
            {
                int r = dgvItems.Rows.Add(
                    i.ItemId,
                    i.ItemCode,
                    i.ItemName,
                    i.CategoryName,
                    i.Unit,
                    $"₱{i.UnitCost:N2}",
                    i.QuantityOnHand,
                    i.ReorderLevel,
                    i.DateAdded.ToString("yyyy-MM-dd"),
                    i.Status
                );

                if (i.Status == "Inactive")
                {
                    dgvItems.Rows[r].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }
        catch
        {
            // Ignore during setup
        }
    }

    private async Task LoadDashboardViewAsync()
    {
        try
        {
            var search = txtDashSearch.Text.Trim();
            var cat = cmbDashCategory.SelectedItem?.ToString();
            var lowOnly = chkDashLowStockOnly.Checked;

            var viewItems = await _itemRepo.GetInventoryStatusViewAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                viewItems = viewItems.Where(x => x.ItemCode.Contains(search, StringComparison.OrdinalIgnoreCase) || x.ItemName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(cat) && cat != "All Categories")
            {
                viewItems = viewItems.Where(x => x.CategoryName.Equals(cat, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (lowOnly)
            {
                viewItems = viewItems.Where(x => x.StockStatus == "Low Stock" || x.StockStatus == "Out of Stock").ToList();
            }

            dgvInventoryStatus.Rows.Clear();
            foreach (var item in viewItems)
            {
                string statusBadge = item.StockStatus switch
                {
                    "Out of Stock" => "🔴 Out of Stock",
                    "Low Stock" => "⚠️ Low Stock",
                    _ => "🟢 In Stock"
                };

                int r = dgvInventoryStatus.Rows.Add(
                    item.ItemCode,
                    item.ItemName,
                    item.CategoryName,
                    item.Unit,
                    item.QuantityOnHand,
                    item.ReorderLevel,
                    statusBadge
                );

                if (item.StockStatus == "Out of Stock")
                {
                    dgvInventoryStatus.Rows[r].Cells["StockStatus"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                    dgvInventoryStatus.Rows[r].Cells["StockStatus"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (item.StockStatus == "Low Stock")
                {
                    dgvInventoryStatus.Rows[r].Cells["StockStatus"].Style.ForeColor = Color.FromArgb(217, 119, 6);
                    dgvInventoryStatus.Rows[r].Cells["StockStatus"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else
                {
                    dgvInventoryStatus.Rows[r].Cells["StockStatus"].Style.ForeColor = Color.FromArgb(22, 163, 74);
                }
            }
        }
        catch
        {
            // View query fallback
        }
    }

    private void PopulateSelectedItem()
    {
        if (dgvItems.SelectedRows.Count == 0) return;
        var row = dgvItems.SelectedRows[0];
        if (row.Cells["ItemId"].Value == null) return;

        _selectedItemId = Convert.ToInt32(row.Cells["ItemId"].Value);
        txtItemCode.Text = row.Cells["ItemCode"].Value?.ToString() ?? "";
        txtItemName.Text = row.Cells["ItemName"].Value?.ToString() ?? "";
        cmbItemUnit.Text = row.Cells["Unit"].Value?.ToString() ?? "pc";
        cmbItemStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "Active";

        var costStr = row.Cells["UnitCost"].Value?.ToString()?.Replace("₱", "").Replace(",", "").Trim() ?? "0";
        if (decimal.TryParse(costStr, out var cost)) numItemCost.Value = cost;

        var reorderStr = row.Cells["ReorderLevel"].Value?.ToString() ?? "10";
        if (int.TryParse(reorderStr, out var reorder)) numItemReorder.Value = reorder;

        var catName = row.Cells["CategoryName"].Value?.ToString();
        for (int i = 0; i < cmbItemCategory.Items.Count; i++)
        {
            if (cmbItemCategory.Items[i] is Category cat && cat.CategoryName == catName)
            {
                cmbItemCategory.SelectedIndex = i;
                break;
            }
        }

        btnItemUpdate.Enabled = true;
        btnItemDeactivate.Enabled = true;
    }

    private void ClearItemForm()
    {
        _selectedItemId = 0;
        txtItemCode.Clear();
        txtItemName.Clear();
        txtItemDesc.Clear();
        cmbItemUnit.Text = "pc";
        numItemCost.Value = 0;
        numItemReorder.Value = 10;
        cmbItemStatus.SelectedIndex = 0;
        btnItemUpdate.Enabled = false;
        btnItemDeactivate.Enabled = false;
        dgvItems.ClearSelection();
    }

    private async Task SaveItemAsync(bool isNew)
    {
        var code = txtItemCode.Text.Trim();
        var name = txtItemName.Text.Trim();

        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Please enter Item Code and Item Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbItemCategory.SelectedItem is not Category cat)
        {
            MessageBox.Show("Please select a Category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (await _itemRepo.ItemCodeExistsAsync(code, isNew ? null : _selectedItemId))
        {
            MessageBox.Show($"Item Code '{code}' already exists! Code must be unique.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var item = new Item
        {
            ItemId = _selectedItemId,
            ItemCode = code,
            ItemName = name,
            Description = txtItemDesc.Text.Trim(),
            CategoryId = cat.CategoryId,
            Unit = cmbItemUnit.Text.Trim(),
            UnitCost = numItemCost.Value,
            ReorderLevel = (int)numItemReorder.Value,
            DateAdded = DateTime.Today,
            CreatedBy = SessionManager.CurrentUser?.UserId,
            Status = cmbItemStatus.SelectedItem?.ToString() ?? "Active"
        };

        try
        {
            if (isNew)
            {
                await _itemRepo.AddAsync(item);
                MessageBox.Show($"Item '{item.ItemName}' added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                await _itemRepo.UpdateAsync(item);
                MessageBox.Show($"Item '{item.ItemName}' updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            ClearItemForm();
            await LoadAllDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving item: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task ToggleItemStatusAsync()
    {
        if (_selectedItemId == 0) return;
        var currentStatus = cmbItemStatus.SelectedItem?.ToString() ?? "Active";
        var newStatus = currentStatus == "Active" ? "Inactive" : "Active";

        var confirm = MessageBox.Show(
            $"Items are deactivated instead of deleted to protect transaction history.\n\nChange status to '{newStatus}'?",
            "Confirm Status Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            await _itemRepo.SetStatusAsync(_selectedItemId, newStatus);
            ClearItemForm();
            await LoadAllDataAsync();
        }
    }

    private static DataGridView CreateModernGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(241, 245, 249),
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowTemplate = { Height = 36 },
            EnableHeadersVisualStyles = false
        };

        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229); // Interoly Soft Mint
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(6, 78, 59);    // Dark Emerald Green
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        return grid;
    }


    #endregion
}
