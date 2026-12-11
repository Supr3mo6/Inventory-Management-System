namespace ProductInventorySystem.Forms;

public class ConnectionSettingsForm : Form
{
    private TextBox txtServer = null!;
    private NumericUpDown numPort = null!;
    private TextBox txtUser = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private TextBox txtDatabase = null!;
    private Label lblStatus = null!;
    private Button btnTest = null!;
    private Button btnInit = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    public bool ConfigurationChanged { get; private set; }

    public ConnectionSettingsForm()
    {
        InitializeComponents();
        LoadCurrentConfig();
    }

    private void InitializeComponents()
    {
        this.Text = "Database Connection Settings";
        this.Size = new Size(640, 550);
        this.FormBorderStyle = FormBorderStyle.None;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Font = new Font("Segoe UI", 9.5F);
        this.BackColor = Color.White;

        // Main container
        var mainPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(0)
        };

        // Header bar
        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = Color.FromArgb(37, 99, 235),
            Padding = new Padding(32, 20, 20, 20)
        };

        var btnClose = new Button
        {
            Text = "✕",
            Location = new Point(592, 12),
            Size = new Size(36, 36),
            BackColor = Color.Transparent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 14F),
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (s, e) => this.Close();

        var titleLabel = new Label
        {
            Text = "⚙  Database Connection",
            Font = new Font("Segoe UI", 17.5F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(32, 22),
            AutoSize = true
        };

        var subtitleLabel = new Label
        {
            Text = "Configure your MySQL server connection settings",
            ForeColor = Color.FromArgb(224, 231, 255),
            Font = new Font("Segoe UI", 10F),
            Location = new Point(34, 58),
            AutoSize = true
        };

        headerPanel.Controls.AddRange(new Control[] { btnClose, titleLabel, subtitleLabel });

        // Content panel
        var contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(0),
            AutoScroll = false
        };

        int top = 28;
        int labelLeft = 36;
        int labelWidth = 142;
        int inputLeft = 186;
        int inputWidth = 414;
        int rowSpacing = 48;

        // Server
        var lblServer = new Label 
        { 
            Text = "Host / Server:", 
            Location = new Point(labelLeft, top), 
            Size = new Size(labelWidth, 26),
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        txtServer = new TextBox 
        { 
            Location = new Point(inputLeft, top), 
            Width = inputWidth,
            Font = new Font("Segoe UI", 10.5F),
            BorderStyle = BorderStyle.FixedSingle
        };
        top += rowSpacing;

        // Port
        var lblPort = new Label 
        { 
            Text = "Port:", 
            Location = new Point(labelLeft, top), 
            Size = new Size(labelWidth, 26),
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        numPort = new NumericUpDown 
        { 
            Location = new Point(inputLeft, top), 
            Width = 120, 
            Minimum = 1, 
            Maximum = 65535, 
            Value = 3307,
            Font = new Font("Segoe UI", 10.5F),
            BorderStyle = BorderStyle.FixedSingle
        };
        var lblPortHint = new Label 
        { 
            Text = "(Default: 3306 or 3307)", 
            Location = new Point(inputLeft + 132, top + 4), 
            AutoSize = true, 
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 9.5F)
        };
        top += rowSpacing;

        // Database
        var lblDatabase = new Label 
        { 
            Text = "Database Name:", 
            Location = new Point(labelLeft, top), 
            Size = new Size(labelWidth, 26),
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        txtDatabase = new TextBox 
        { 
            Location = new Point(inputLeft, top), 
            Width = inputWidth,
            Font = new Font("Segoe UI", 10.5F),
            BorderStyle = BorderStyle.FixedSingle
        };
        top += rowSpacing;

        // User
        var lblUser = new Label 
        { 
            Text = "User Name:", 
            Location = new Point(labelLeft, top), 
            Size = new Size(labelWidth, 26),
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        txtUser = new TextBox 
        { 
            Location = new Point(inputLeft, top), 
            Width = inputWidth,
            Font = new Font("Segoe UI", 10.5F),
            BorderStyle = BorderStyle.FixedSingle
        };
        top += rowSpacing;

        // Password
        var lblPassword = new Label 
        { 
            Text = "Password:", 
            Location = new Point(labelLeft, top), 
            Size = new Size(labelWidth, 26),
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(220, 38, 38),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        txtPassword = new TextBox 
        { 
            Location = new Point(inputLeft, top), 
            Width = inputWidth - 88, 
            UseSystemPasswordChar = true,
            Font = new Font("Segoe UI", 10.5F),
            BorderStyle = BorderStyle.FixedSingle
        };
        chkShowPassword = new CheckBox 
        { 
            Text = "Show", 
            Location = new Point(inputLeft + inputWidth - 76, top + 3), 
            AutoSize = true,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(51, 65, 85)
        };
        chkShowPassword.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        top += 56;

        // Status label
        lblStatus = new Label
        {
            Location = new Point(labelLeft, top),
            Size = new Size(564, 52),
            Text = "✓ Ready to connect. Enter your password and click 'Test Connection'.",
            ForeColor = Color.FromArgb(5, 150, 105),
            Font = new Font("Segoe UI", 9.5F),
            BackColor = Color.FromArgb(240, 253, 244),
            Padding = new Padding(14, 8, 14, 8),
            TextAlign = ContentAlignment.MiddleLeft
        };
        top += 70;

        // Action buttons evenly aligned across 36..600 (564px total)
        btnTest = new Button
        {
            Text = "🔍  Test Connection",
            Location = new Point(36, top),
            Size = new Size(165, 42),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnTest.FlatAppearance.BorderSize = 0;
        btnTest.Click += async (s, e) => await TestConnectionAsync();
        btnTest.MouseEnter += (s, e) => btnTest.BackColor = Color.FromArgb(29, 78, 216);
        btnTest.MouseLeave += (s, e) => btnTest.BackColor = Color.FromArgb(37, 99, 235);

        btnInit = new Button
        {
            Text = "⚙  Initialize DB",
            Location = new Point(211, top),
            Size = new Size(138, 42),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnInit.FlatAppearance.BorderSize = 0;
        btnInit.Click += async (s, e) => await InitializeDatabaseAsync();
        btnInit.MouseEnter += (s, e) => btnInit.BackColor = Color.FromArgb(5, 150, 105);
        btnInit.MouseLeave += (s, e) => btnInit.BackColor = Color.FromArgb(16, 185, 129);

        btnSave = new Button
        {
            Text = "💾  Save & Apply",
            Location = new Point(359, top),
            Size = new Size(138, 42),
            BackColor = Color.FromArgb(5, 150, 105),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += (s, e) => SaveAndClose();
        btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(4, 120, 87);
        btnSave.MouseLeave += (s, e) => btnSave.BackColor = Color.FromArgb(5, 150, 105);

        btnCancel = new Button
        {
            Text = "Cancel",
            Location = new Point(507, top),
            Size = new Size(93, 42),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(51, 65, 85),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.Click += (s, e) => this.Close();
        btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.FromArgb(241, 245, 249);
        btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.FromArgb(248, 250, 252);

        contentPanel.Controls.AddRange(new Control[] {
            lblServer, txtServer,
            lblPort, numPort, lblPortHint,
            lblDatabase, txtDatabase,
            lblUser, txtUser,
            lblPassword, txtPassword, chkShowPassword,
            lblStatus,
            btnTest, btnInit, btnSave, btnCancel
        });

        mainPanel.Controls.Add(contentPanel);
        mainPanel.Controls.Add(headerPanel);
        this.Controls.Add(mainPanel);
        this.CancelButton = btnCancel;

        // Enable form dragging
        MouseEventHandler dragHandler = (s, e) => {
            if (e.Button == MouseButtons.Left) {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        };
        this.MouseDown += dragHandler;
        headerPanel.MouseDown += dragHandler;
        titleLabel.MouseDown += dragHandler;
        subtitleLabel.MouseDown += dragHandler;
    }

    // Native methods for dragging borderless form
    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    }

    private void LoadCurrentConfig()
    {
        txtServer.Text = Data.DatabaseConfig.Server;
        numPort.Value = Data.DatabaseConfig.Port;
        txtDatabase.Text = Data.DatabaseConfig.Database;
        txtUser.Text = Data.DatabaseConfig.UserId;
        txtPassword.Text = Data.DatabaseConfig.Password;
    }

    private void ApplyFormToConfig()
    {
        Data.DatabaseConfig.Server = txtServer.Text.Trim();
        Data.DatabaseConfig.Port = (uint)numPort.Value;
        Data.DatabaseConfig.Database = txtDatabase.Text.Trim();
        Data.DatabaseConfig.UserId = txtUser.Text.Trim();
        Data.DatabaseConfig.Password = txtPassword.Text;
    }

    private async Task TestConnectionAsync()
    {
        ApplyFormToConfig();
        lblStatus.ForeColor = Color.FromArgb(37, 99, 235);
        lblStatus.BackColor = Color.FromArgb(239, 246, 255);
        lblStatus.Text = $"⟳ Testing connection to MySQL at {Data.DatabaseConfig.Server}:{Data.DatabaseConfig.Port}...";
        btnTest.Enabled = false;

        try
        {
            var result = await Data.DatabaseHelper.TestConnectionAsync();
            if (result.Success)
            {
                lblStatus.ForeColor = Color.FromArgb(5, 150, 105);
                lblStatus.BackColor = Color.FromArgb(240, 253, 244);
                lblStatus.Text = $"✓ Connection SUCCESS: MySQL Server on port {Data.DatabaseConfig.Port} is connected!";
                MessageBox.Show("Successfully connected to MySQL Server!\n\nYou can now click 'Save & Apply' or 'Initialize DB'.", "Connection Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
                lblStatus.BackColor = Color.FromArgb(254, 242, 242);
                lblStatus.Text = "✗ Connection FAILED. Check password or port.";
                MessageBox.Show(result.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        finally
        {
            btnTest.Enabled = true;
        }
    }

    private async Task InitializeDatabaseAsync()
    {
        ApplyFormToConfig();
        lblStatus.ForeColor = Color.FromArgb(37, 99, 235);
        lblStatus.BackColor = Color.FromArgb(239, 246, 255);
        lblStatus.Text = "⟳ Initializing database schema and tables...";
        btnInit.Enabled = false;

        try
        {
            var result = await Data.DatabaseHelper.InitializeDatabaseAsync();
            if (result.Success)
            {
                lblStatus.ForeColor = Color.FromArgb(5, 150, 105);
                lblStatus.BackColor = Color.FromArgb(240, 253, 244);
                lblStatus.Text = "✓ Database and tables verified successfully!";
                MessageBox.Show(result.Message, "Database Initializer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
                lblStatus.BackColor = Color.FromArgb(254, 242, 242);
                lblStatus.Text = "✗ Initialization failed.";
                MessageBox.Show(result.Message, "Database Initializer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            btnInit.Enabled = true;
        }
    }

    private void SaveAndClose()
    {
        ApplyFormToConfig();
        Data.DatabaseConfig.Save(); // Persists to dbsettings.json
        ConfigurationChanged = true;
        this.DialogResult = DialogResult.OK;
        this.Close();
    }
}
