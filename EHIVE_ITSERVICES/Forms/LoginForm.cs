    using ProductInventorySystem.Data;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Forms;

public class LoginForm : Form
{
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private Button btnLogin = null!;
    private Button btnSettings = null!;
    private Button btnQuickAdmin = null!;
    private Button btnQuickStaff = null!;
    private Label lblError = null!;
    private readonly UserRepository _userRepository;

    public LoginForm()
    {
        _userRepository = new UserRepository();
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        this.Text = "Sign In — EHIVE IT SERVICES";
        this.Size = new Size(900, 580);
        this.FormBorderStyle = FormBorderStyle.None;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5F);
        this.BackColor = Color.White;

        // Modern drop shadow effect
        var mainContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(0)
        };

        // 1. Left Branding Banner - Enhanced Professional Design
        var leftPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 380,
            BackColor = Color.FromArgb(15, 23, 42), // Modern Navy Slate
            Padding = new Padding(0)
        };

        // Top Brand Header Card (hosts icon + title so nothing is ever hidden behind it)
        var gradientOverlay = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(380, 192),
            BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(0)
        };

        var pnlBrandContent = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(40, 26, 30, 16)
        };

        var lblBrandIcon = new Label
        {
            Text = "⚡",
            Font = new Font("Segoe UI", 36F, FontStyle.Bold),
            ForeColor = Color.FromArgb(56, 189, 248), // Bright Cyan
            BackColor = Color.Transparent,
            Dock = DockStyle.Top,
            Height = 60,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblBrandName = new Label
        {
            Text = "EHIVE",
            Font = new Font("Segoe UI", 26F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Dock = DockStyle.Top,
            Height = 48,
            TextAlign = ContentAlignment.BottomLeft
        };

        var lblBrandSub = new Label
        {
            Text = "IT SERVICES",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(56, 189, 248),
            BackColor = Color.Transparent,
            Dock = DockStyle.Top,
            Height = 26,
            TextAlign = ContentAlignment.TopLeft
        };

        var brandAccentLine = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 2,
            BackColor = Color.FromArgb(56, 189, 248)
        };

        pnlBrandContent.Controls.Add(lblBrandSub);
        pnlBrandContent.Controls.Add(lblBrandName);
        pnlBrandContent.Controls.Add(lblBrandIcon);
        gradientOverlay.Controls.Add(pnlBrandContent);
        gradientOverlay.Controls.Add(brandAccentLine);

        var lblTagline = new Label
        {
            Text = "Inventory Management\nStock Tracking System",
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(40, 224),
            Size = new Size(300, 68)
        };

        var featuresList = new Panel
        {
            Location = new Point(40, 308),
            Size = new Size(300, 140),
            BackColor = Color.Transparent
        };

        string[] features = {
            "⚡ Real-time stock monitoring",
            "🔔 Automatic reorder alerts",
            "📦 Multi-item transactions",
            "🔒 Secure role-based access"
        };

        int featureY = 0;
        foreach (var feature in features)
        {
            var lblFeature = new Label
            {
                Text = feature,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(0, featureY),
                AutoSize = true
            };
            featuresList.Controls.Add(lblFeature);
            featureY += 32;
        }

        var lblVersion = new Label
        {
            Text = $"MySQL Port: {DatabaseConfig.Port}",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(40, 505),
            AutoSize = true
        };

        leftPanel.Controls.AddRange(new Control[] {
            gradientOverlay, lblTagline, featuresList, lblVersion
        });

        // 2. Right Form Container - Modern Clean Design
        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(60, 50, 60, 50)
        };

        // Close button for borderless form
        var btnClose = new Button
        {
            Text = "✕",
            Location = new Point(455, 15),
            Size = new Size(35, 35),
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(148, 163, 184),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 14F),
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (s, e) => this.Close();
        btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.FromArgb(220, 38, 38);
        btnClose.MouseLeave += (s, e) => btnClose.ForeColor = Color.FromArgb(148, 163, 184);

        var lblWelcome = new Label
        {
            Text = "Welcome Back",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(60, 42),
            AutoSize = true
        };

        var lblLoginBadge = new Label
        {
            Text = "LOGIN",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(29, 78, 216),
            BackColor = Color.FromArgb(239, 246, 255),
            Location = new Point(60, 90),
            Size = new Size(76, 28),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblInstruction = new Label
        {
            Text = "Sign in with your username and password.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(146, 94),
            AutoSize = true
        };

        int top = 140;
        int inputWidth = 400;

        // Username field with modern styling
        var lblUser = new Label
        {
            Text = "Username",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Location = new Point(60, top),
            AutoSize = true
        };
        top += 26;

        txtUsername = new TextBox
        {
            Location = new Point(60, top),
            Width = inputWidth,
            Height = 38,
            Font = new Font("Segoe UI", 11.5F),
            Text = "admin",
            BorderStyle = BorderStyle.FixedSingle
        };
        top += 48;

        // Password
        var lblPass = new Label
        {
            Text = "Password",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Location = new Point(60, top),
            AutoSize = true
        };

        chkShowPassword = new CheckBox
        {
            Text = "Show password",
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(334, top - 1),
            AutoSize = true,
            Cursor = Cursors.Hand
        };
        chkShowPassword.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        top += 26;

        txtPassword = new TextBox
        {
            Location = new Point(60, top),
            Width = inputWidth,
            Height = 38,
            Font = new Font("Segoe UI", 11.5F),
            UseSystemPasswordChar = true,
            Text = "admin123",
            BorderStyle = BorderStyle.FixedSingle
        };
        top += 42;

        // Error message label
        lblError = new Label
        {
            Location = new Point(60, top),
            Size = new Size(inputWidth, 34),
            ForeColor = Color.FromArgb(220, 38, 38),
            Font = new Font("Segoe UI", 9.5F),
            TextAlign = ContentAlignment.MiddleLeft
        };
        top += 40;

        // Login Button - Modern gradient-style
        btnLogin = new Button
        {
            Text = "LOGIN  →",
            Location = new Point(60, top),
            Width = 252,
            Height = 48,
            BackColor = Color.FromArgb(37, 99, 235), // Royal Blue
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Click += async (s, e) => await AttemptLoginAsync();
        btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(29, 78, 216);
        btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(37, 99, 235);

        btnSettings = new Button
        {
            Text = "⚙  DB Settings",
            Location = new Point(322, top),
            Width = 138,
            Height = 48,
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(51, 65, 85),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSettings.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnSettings.FlatAppearance.BorderSize = 1;
        btnSettings.Click += (s, e) =>
        {
            using var settings = new ConnectionSettingsForm();
            settings.ShowDialog(this);
        };
        btnSettings.MouseEnter += (s, e) => btnSettings.BackColor = Color.FromArgb(241, 245, 249);
        btnSettings.MouseLeave += (s, e) => btnSettings.BackColor = Color.FromArgb(248, 250, 252);
        top += 66;

        // Quick Demo Fill Panel - Enhanced Design
        var pnlQuick = new Panel
        {
            Location = new Point(60, top),
            Size = new Size(inputWidth, 94),
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.None,
            Padding = new Padding(16, 12, 16, 14)
        };

        var lblQuick = new Label
        {
            Text = "Quick Login",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Top,
            Height = 24
        };

        btnQuickAdmin = new Button
        {
            Text = "👑  Admin Account",
            Location = new Point(16, 42),
            Size = new Size(180, 38),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnQuickAdmin.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnQuickAdmin.Click += (s, e) =>
        {
            txtUsername.Text = "admin";
            txtPassword.Text = "123321";
            lblError.Text = "";
        };
        btnQuickAdmin.MouseEnter += (s, e) => {
            btnQuickAdmin.BackColor = Color.FromArgb(241, 245, 249);
            btnQuickAdmin.ForeColor = Color.FromArgb(37, 99, 235);
        };
        btnQuickAdmin.MouseLeave += (s, e) => {
            btnQuickAdmin.BackColor = Color.White;
            btnQuickAdmin.ForeColor = Color.FromArgb(30, 41, 59);
        };

        btnQuickStaff = new Button
        {
            Text = "👤  Staff Account",
            Location = new Point(204, 42),
            Size = new Size(180, 38),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnQuickStaff.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnQuickStaff.Click += (s, e) =>
        {
            txtUsername.Text = "jdelacruz";
            txtPassword.Text = "staff123";
            lblError.Text = "";
        };
        btnQuickStaff.MouseEnter += (s, e) => {
            btnQuickStaff.BackColor = Color.FromArgb(241, 245, 249);
            btnQuickStaff.ForeColor = Color.FromArgb(37, 99, 235);
        };
        btnQuickStaff.MouseLeave += (s, e) => {
            btnQuickStaff.BackColor = Color.White;
            btnQuickStaff.ForeColor = Color.FromArgb(30, 41, 59);
        };

        pnlQuick.Controls.AddRange(new Control[] { lblQuick, btnQuickAdmin, btnQuickStaff });

        rightPanel.Controls.AddRange(new Control[] {
            btnClose, lblWelcome, lblLoginBadge, lblInstruction,
            lblUser, txtUsername,
            lblPass, chkShowPassword, txtPassword,
            lblError, btnLogin, btnSettings, pnlQuick
        });

        mainContainer.Controls.Add(rightPanel);
        mainContainer.Controls.Add(leftPanel);
        this.Controls.Add(mainContainer);

        this.AcceptButton = btnLogin;
        
        // Enable form dragging across form and branding header controls
        MouseEventHandler dragHandler = (s, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        };
        this.MouseDown += dragHandler;
        leftPanel.MouseDown += dragHandler;
        gradientOverlay.MouseDown += dragHandler;
        pnlBrandContent.MouseDown += dragHandler;
        lblBrandIcon.MouseDown += dragHandler;
        lblBrandName.MouseDown += dragHandler;
        lblBrandSub.MouseDown += dragHandler;
    }

    // Native methods for dragging borderless form
    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    }

    private async Task AttemptLoginAsync()
    {
        var username = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            lblError.Text = "Please enter both username and password.";
            return;
        }

        btnLogin.Enabled = false;
        lblError.ForeColor = Color.FromArgb(37, 99, 235);
        lblError.Text = "Connecting and authenticating...";

        try
        {
            // Auto initialize database if needed
            var initRes = await DatabaseHelper.InitializeDatabaseAsync();
            if (!initRes.Success)
            {
                lblError.ForeColor = Color.Firebrick;
                lblError.Text = "Database connection failed. Please check your MySQL password in 'DB Settings'.";

                var prompt = MessageBox.Show(
                    $"Unable to connect to MySQL on {DatabaseConfig.Server}:{DatabaseConfig.Port} (User: '{DatabaseConfig.UserId}').\n\n" +
                    $"{initRes.Message}\n\n" +
                    "Would you like to open Database Settings now to enter or verify your MySQL password?",
                    "MySQL Connection Required",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (prompt == DialogResult.Yes)
                {
                    using var settings = new ConnectionSettingsForm();
                    if (settings.ShowDialog(this) == DialogResult.OK)
                    {
                        await AttemptLoginAsync();
                        return;
                    }
                }
                return;
            }

            var user = await _userRepository.AuthenticateAsync(username, password);
            if (user != null)
            {
                SessionManager.CurrentUser = user;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblError.ForeColor = Color.Firebrick;
                lblError.Text = "Invalid username or password, or account is inactive.";
            }
        }
        catch (Exception ex)
        {
            lblError.ForeColor = Color.Firebrick;
            lblError.Text = $"Login error: {ex.Message}";
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }
}
