using System.Data;
using ProductInventorySystem.Data;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Forms;

/// <summary>
/// Enterprise-grade Supplier & Vendor Management Module
/// Professional UI with advanced features for managing supply chain partners
/// </summary>
public class SupplierManagementForm : Form
{
    private readonly SupplierRepository _supplierRepo;
    
    // UI Components - Main Layout
    private Panel headerPanel = null!;
    private Panel searchPanel = null!;
    
    // Header Components
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Button btnClose = null!;
    
    // Search & Filter Components
    private TextBox txtSearch = null!;
    private ComboBox cmbFilterStatus = null!;
    private Button btnSearch = null!;
    private Button btnClearFilter = null!;
    private Button btnAddNew = null!;
    private Button btnExport = null!;
    
    // Data Grid
    private DataGridView dgvSuppliers = null!;
    
    // Details Form Components
    private Label lblFormMode = null!;
    private TextBox txtSupplierId = null!;
    private TextBox txtSupplierName = null!;
    private TextBox txtContactPerson = null!;
    private TextBox txtPhoneNumber = null!;
    private TextBox txtEmail = null!;
    private TextBox txtAddress = null!;
    private TextBox txtCity = null!;
    private TextBox txtCountry = null!;
    private ComboBox cmbStatus = null!;
    private RichTextBox txtNotes = null!;
    private DateTimePicker dtpDateAdded = null!;
    
    // Action Buttons
    private Button btnSave = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnCancel = null!;
    private Button btnViewHistory = null!;
    
    // State Management
    private int _selectedSupplierId = 0;

    public SupplierManagementForm()
    {
        _supplierRepo = new SupplierRepository();
        InitializeComponents();
        LoadSuppliers();
    }

    private void InitializeComponents()
    {
        // ═══════════════════════════════════════════════════════════════
        // FORM CONFIGURATION - Professional Enterprise Design
        // ═══════════════════════════════════════════════════════════════
        this.Text = "Supplier & Vendor Management - EHIVE IT SERVICES";
        this.Size = new Size(1400, 900);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.MinimumSize = new Size(1200, 800);
        this.Font = new Font("Segoe UI", 9.5F);
        this.BackColor = Color.FromArgb(248, 250, 252);
        this.FormBorderStyle = FormBorderStyle.None;

        // Main Container
        var mainContainer = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0)
        };

        // ═══════════════════════════════════════════════════════════════
        // HEADER SECTION - Modern Gradient Header
        // ═══════════════════════════════════════════════════════════════
        BuildHeaderSection();

        // ═══════════════════════════════════════════════════════════════
        // SEARCH & FILTER TOOLBAR
        // ═══════════════════════════════════════════════════════════════
        BuildSearchSection();

        // ═══════════════════════════════════════════════════════════════
        // MAIN CONTENT AREA - Split Layout
        // ═══════════════════════════════════════════════════════════════
        var splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 450,
            SplitterWidth = 8,
            BackColor = Color.FromArgb(203, 213, 225),
            Panel1MinSize = 300,
            Panel2MinSize = 300
        };

        // Top Panel: Data Grid
        BuildDataGridSection(splitContainer.Panel1);

        // Bottom Panel: Details Form
        BuildDetailsSection(splitContainer.Panel2);

        mainContainer.Controls.Add(splitContainer);
        mainContainer.Controls.Add(searchPanel);
        mainContainer.Controls.Add(headerPanel);

        this.Controls.Add(mainContainer);

        // Enable dragging
        this.MouseDown += Form_MouseDown;
        headerPanel.MouseDown += Form_MouseDown;
    }

    private void BuildHeaderSection()
    {
        headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 100,
            BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(30, 20, 30, 20)
        };

        // Close Button
        btnClose = new Button
        {
            Text = "✕",
            Location = new Point(1340, 15),
            Size = new Size(40, 40),
            BackColor = Color.Transparent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 16F),
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (s, e) => this.Close();
        btnClose.MouseEnter += (s, e) => btnClose.BackColor = Color.FromArgb(220, 38, 38);
        btnClose.MouseLeave += (s, e) => btnClose.BackColor = Color.Transparent;

        // Title
        lblTitle = new Label
        {
            Text = "🏢  Supplier & Vendor Management",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(30, 20),
            AutoSize = true
        };

        // Subtitle
        lblSubtitle = new Label
        {
            Text = "Comprehensive supply chain partner management • Contact tracking • Performance monitoring",
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(203, 213, 225),
            Location = new Point(32, 58),
            AutoSize = true
        };

        headerPanel.Controls.AddRange(new Control[] { btnClose, lblTitle, lblSubtitle });
    }

    private void BuildSearchSection()
    {
        searchPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 80,
            BackColor = Color.White,
            Padding = new Padding(30, 15, 30, 15)
        };

        // Search Label
        var lblSearch = new Label
        {
            Text = "🔍 Search Suppliers:",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Location = new Point(30, 18),
            AutoSize = true
        };

        // Search TextBox
        txtSearch = new TextBox
        {
            Location = new Point(170, 15),
            Width = 300,
            Height = 36,
            Font = new Font("Segoe UI", 11F),
            PlaceholderText = "Search by name, contact, phone, or email..."
        };

        // Filter Status
        var lblFilter = new Label
        {
            Text = "Status:",
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(490, 18),
            AutoSize = true
        };

        cmbFilterStatus = new ComboBox
        {
            Location = new Point(550, 15),
            Width = 150,
            Height = 36,
            Font = new Font("Segoe UI", 10F),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbFilterStatus.Items.AddRange(new object[] { "All Suppliers", "Active Only", "Inactive Only" });
        cmbFilterStatus.SelectedIndex = 0;

        // Search Button
        btnSearch = new Button
        {
            Text = "🔍 Search",
            Location = new Point(720, 13),
            Size = new Size(120, 40),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Click += (s, e) => SearchSuppliers();
        btnSearch.MouseEnter += (s, e) => btnSearch.BackColor = Color.FromArgb(29, 78, 216);
        btnSearch.MouseLeave += (s, e) => btnSearch.BackColor = Color.FromArgb(37, 99, 235);

        // Clear Filter Button
        btnClearFilter = new Button
        {
            Text = "✖ Clear",
            Location = new Point(850, 13),
            Size = new Size(100, 40),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(100, 116, 139),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F),
            Cursor = Cursors.Hand
        };
        btnClearFilter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClearFilter.Click += (s, e) => ClearFilters();

        // Add New Button
        btnAddNew = new Button
        {
            Text = "+ Add New Supplier",
            Location = new Point(1050, 13),
            Size = new Size(170, 40),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnAddNew.FlatAppearance.BorderSize = 0;
        btnAddNew.Click += (s, e) => ResetToAddMode();
        btnAddNew.MouseEnter += (s, e) => btnAddNew.BackColor = Color.FromArgb(5, 150, 105);
        btnAddNew.MouseLeave += (s, e) => btnAddNew.BackColor = Color.FromArgb(16, 185, 129);

        // Export Button
        btnExport = new Button
        {
            Text = "📤 Export",
            Location = new Point(1230, 13),
            Size = new Size(110, 40),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(51, 65, 85),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnExport.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnExport.Click += (s, e) => ExportToCSV();

        searchPanel.Controls.AddRange(new Control[] {
            lblSearch, txtSearch, lblFilter, cmbFilterStatus,
            btnSearch, btnClearFilter, btnAddNew, btnExport
        });
    }

    private void BuildDataGridSection(Panel panel)
    {
        panel.BackColor = Color.White;
        panel.Padding = new Padding(30, 20, 30, 20);

        var lblGridTitle = new Label
        {
            Text = "📋 Supplier Directory",
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Top,
            Height = 35
        };

        var lblGridSub = new Label
        {
            Text = "Click on any row to view and edit supplier details",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Top,
            Height = 25
        };

        dgvSuppliers = CreateProfessionalDataGrid();
        dgvSuppliers.Dock = DockStyle.Fill;
        
        // Configure columns
        dgvSuppliers.Columns.Add("SupplierId", "ID");
        dgvSuppliers.Columns["SupplierId"].Width = 60;
        
        dgvSuppliers.Columns.Add("SupplierName", "Supplier Name");
        dgvSuppliers.Columns["SupplierName"].Width = 220;
        
        dgvSuppliers.Columns.Add("ContactPerson", "Contact Person");
        dgvSuppliers.Columns["ContactPerson"].Width = 180;
        
        dgvSuppliers.Columns.Add("Phone", "Phone");
        dgvSuppliers.Columns["Phone"].Width = 140;
        
        dgvSuppliers.Columns.Add("Email", "Email Address");
        dgvSuppliers.Columns["Email"].Width = 220;
        
        dgvSuppliers.Columns.Add("Address", "Address");
        dgvSuppliers.Columns["Address"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        
        dgvSuppliers.CellClick += DgvSuppliers_CellClick;
        dgvSuppliers.CellFormatting += DgvSuppliers_CellFormatting;

        panel.Controls.Add(dgvSuppliers);
        panel.Controls.Add(lblGridSub);
        panel.Controls.Add(lblGridTitle);
    }

    private void BuildDetailsSection(Panel panel)
    {
        panel.BackColor = Color.FromArgb(248, 250, 252);
        panel.Padding = new Padding(30, 20, 30, 20);

        // Form Header
        var formHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 65,
            BackColor = Color.Transparent
        };

        lblFormMode = new Label
        {
            Text = "➕  ADD NEW SUPPLIER",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(16, 185, 129),
            Location = new Point(0, 10),
            Size = new Size(250, 42),
            TextAlign = ContentAlignment.MiddleCenter
        };
        formHeader.Controls.Add(lblFormMode);

        // Form Container with White Background
        var formContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(30, 20, 30, 20)
        };

        // Create form fields in a professional grid layout
        int col1X = 30;
        int col2X = 400;
        int col3X = 770;
        int rowY = 20;
        int rowHeight = 70;

        // Row 1: Supplier ID, Supplier Name, Contact Person
        formContainer.Controls.Add(CreateLabel("Supplier ID", col1X, rowY));
        txtSupplierId = CreateTextBox(col1X, rowY + 25, 150);
        txtSupplierId.ReadOnly = true;
        txtSupplierId.BackColor = Color.FromArgb(241, 245, 249);
        formContainer.Controls.Add(txtSupplierId);

        formContainer.Controls.Add(CreateLabel("Supplier Name *", col2X, rowY, true));
        txtSupplierName = CreateTextBox(col2X, rowY + 25, 320);
        formContainer.Controls.Add(txtSupplierName);

        formContainer.Controls.Add(CreateLabel("Contact Person", col3X, rowY));
        txtContactPerson = CreateTextBox(col3X, rowY + 25, 320);
        formContainer.Controls.Add(txtContactPerson);

        rowY += rowHeight;

        // Row 2: Phone, Email, Status
        formContainer.Controls.Add(CreateLabel("Phone Number", col1X, rowY));
        txtPhoneNumber = CreateTextBox(col1X, rowY + 25, 180);
        formContainer.Controls.Add(txtPhoneNumber);

        formContainer.Controls.Add(CreateLabel("Email Address", col2X, rowY));
        txtEmail = CreateTextBox(col2X, rowY + 25, 320);
        formContainer.Controls.Add(txtEmail);

        formContainer.Controls.Add(CreateLabel("Status *", col3X, rowY, true));
        cmbStatus = new ComboBox
        {
            Location = new Point(col3X, rowY + 25),
            Width = 180,
            Height = 32,
            Font = new Font("Segoe UI", 10F),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
        cmbStatus.SelectedIndex = 0;
        formContainer.Controls.Add(cmbStatus);

        rowY += rowHeight;

        // Row 3: Address, City, Country
        formContainer.Controls.Add(CreateLabel("Street Address", col1X, rowY));
        txtAddress = CreateTextBox(col1X, rowY + 25, 320);
        formContainer.Controls.Add(txtAddress);

        formContainer.Controls.Add(CreateLabel("City", col2X, rowY));
        txtCity = CreateTextBox(col2X, rowY + 25, 180);
        formContainer.Controls.Add(txtCity);

        formContainer.Controls.Add(CreateLabel("Country", col3X, rowY));
        txtCountry = CreateTextBox(col3X, rowY + 25, 180);
        txtCountry.Text = "Philippines";
        formContainer.Controls.Add(txtCountry);

        rowY += rowHeight;

        // Row 4: Notes (spanning multiple columns)
        formContainer.Controls.Add(CreateLabel("Additional Notes", col1X, rowY));
        txtNotes = new RichTextBox
        {
            Location = new Point(col1X, rowY + 25),
            Size = new Size(690, 60),
            Font = new Font("Segoe UI", 10F)
        };
        formContainer.Controls.Add(txtNotes);

        formContainer.Controls.Add(CreateLabel("Date Added", col3X, rowY));
        dtpDateAdded = new DateTimePicker
        {
            Location = new Point(col3X, rowY + 25),
            Width = 220,
            Format = DateTimePickerFormat.Short,
            Enabled = false
        };
        formContainer.Controls.Add(dtpDateAdded);

        // Action Buttons Panel
        rowY += 100;
        var actionPanel = new Panel
        {
            Location = new Point(col1X, rowY),
            Size = new Size(1100, 50),
            BackColor = Color.Transparent
        };

        btnSave = CreateActionButton("✓  Save Supplier", 0, 0, Color.FromArgb(16, 185, 129));
        btnSave.Click += async (s, e) => await SaveSupplierAsync();

        btnUpdate = CreateActionButton("✓  Update Supplier", 0, 0, Color.FromArgb(37, 99, 235));
        btnUpdate.Click += async (s, e) => await UpdateSupplierAsync();
        btnUpdate.Visible = false;

        btnDelete = CreateActionButton("🗑  Delete", 190, 0, Color.FromArgb(220, 38, 38));
        btnDelete.Click += async (s, e) => await DeleteSupplierAsync();
        btnDelete.Visible = false;

        btnCancel = CreateActionButton("✖  Cancel", 350, 0, Color.FromArgb(100, 116, 139));
        btnCancel.BackColor = Color.FromArgb(248, 250, 252);
        btnCancel.Click += (s, e) => ResetToAddMode();

        btnViewHistory = CreateActionButton("📜  View History", 500, 0, Color.FromArgb(107, 114, 128));
        btnViewHistory.BackColor = Color.FromArgb(248, 250, 252);
        btnViewHistory.Visible = false;

        actionPanel.Controls.AddRange(new Control[] { 
            btnSave, btnUpdate, btnDelete, btnCancel, btnViewHistory 
        });

        formContainer.Controls.Add(actionPanel);

        panel.Controls.Add(formContainer);
        panel.Controls.Add(formHeader);
    }

    private Label CreateLabel(string text, int x, int y, bool required = false)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, required ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = required ? Color.FromArgb(51, 65, 85) : Color.FromArgb(100, 116, 139)
        };
    }

    private TextBox CreateTextBox(int x, int y, int width)
    {
        return new TextBox
        {
            Location = new Point(x, y),
            Width = width,
            Height = 32,
            Font = new Font("Segoe UI", 10F),
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    private Button CreateActionButton(string text, int x, int y, Color bgColor)
    {
        var btn = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(170, 45),
            BackColor = bgColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        
        var originalColor = bgColor;
        var hoverColor = Color.FromArgb(
            Math.Max(bgColor.R - 20, 0),
            Math.Max(bgColor.G - 20, 0),
            Math.Max(bgColor.B - 20, 0)
        );
        
        btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
        btn.MouseLeave += (s, e) => btn.BackColor = originalColor;
        
        return btn;
    }

    private DataGridView CreateProfessionalDataGrid()
    {
        var grid = new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI", 9.5F),
            RowTemplate = { Height = 42 },
            ColumnHeadersHeight = 45,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            EnableHeadersVisualStyles = false,
            AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(248, 250, 252) }
        };

        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

        return grid;
    }

    // ═══════════════════════════════════════════════════════════════
    // EVENT HANDLERS & BUSINESS LOGIC
    // ═══════════════════════════════════════════════════════════════

    private async void LoadSuppliers()
    {
        try
        {
            var suppliers = await _supplierRepo.GetAllAsync();
            dgvSuppliers.Rows.Clear();
            
            foreach (var supplier in suppliers)
            {
                dgvSuppliers.Rows.Add(
                    supplier.SupplierId,
                    supplier.SupplierName,
                    supplier.ContactPerson,
                    supplier.Phone,
                    supplier.Email,
                    supplier.Address
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading suppliers: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvSuppliers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgvSuppliers.Rows[e.RowIndex];
        _selectedSupplierId = Convert.ToInt32(row.Cells["SupplierId"].Value);

        // Populate form fields with null-safe access
        txtSupplierId.Text = _selectedSupplierId.ToString();
        txtSupplierName.Text = row.Cells["SupplierName"].Value?.ToString() ?? "";
        txtContactPerson.Text = row.Cells["ContactPerson"].Value?.ToString() ?? "";
        txtPhoneNumber.Text = row.Cells["Phone"].Value?.ToString() ?? "";
        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
        txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";

        // Update UI for edit mode
        lblFormMode.Text = $"✏  EDIT MODE - ID: {_selectedSupplierId}";
        lblFormMode.BackColor = Color.FromArgb(37, 99, 235);
        
        btnSave.Visible = false;
        btnUpdate.Visible = true;
        btnDelete.Visible = true;
        btnViewHistory.Visible = true;
    }

    private void DgvSuppliers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvSuppliers.Columns[e.ColumnIndex].Name == "SupplierId")
        {
            e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            e.CellStyle.Font = new Font("Segoe UI", 9F);
        }
    }

    private void ResetToAddMode()
    {
        _selectedSupplierId = 0;

        txtSupplierId.Clear();
        txtSupplierName.Clear();
        txtContactPerson.Clear();
        txtPhoneNumber.Clear();
        txtEmail.Clear();
        txtAddress.Clear();
        txtCity.Clear();
        txtCountry.Text = "Philippines";
        txtNotes.Clear();
        cmbStatus.SelectedIndex = 0;
        dtpDateAdded.Value = DateTime.Now;

        dgvSuppliers.ClearSelection();

        lblFormMode.Text = "➕  ADD NEW SUPPLIER";
        lblFormMode.BackColor = Color.FromArgb(16, 185, 129);
        
        btnSave.Visible = true;
        btnUpdate.Visible = false;
        btnDelete.Visible = false;
        btnViewHistory.Visible = false;

        txtSupplierName.Focus();
    }

    private async Task SaveSupplierAsync()
    {
        if (!ValidateForm()) return;

        try
        {
            var supplier = new Supplier
            {
                SupplierName = txtSupplierName.Text.Trim(),
                ContactPerson = txtContactPerson.Text.Trim(),
                Phone = txtPhoneNumber.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };

            await _supplierRepo.AddAsync(supplier);
            MessageBox.Show($"Supplier '{supplier.SupplierName}' added successfully!", 
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            LoadSuppliers();
            ResetToAddMode();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving supplier: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task UpdateSupplierAsync()
    {
        if (!ValidateForm()) return;

        try
        {
            var supplier = new Supplier
            {
                SupplierId = _selectedSupplierId,
                SupplierName = txtSupplierName.Text.Trim(),
                ContactPerson = txtContactPerson.Text.Trim(),
                Phone = txtPhoneNumber.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };

            await _supplierRepo.UpdateAsync(supplier);
            MessageBox.Show($"Supplier '{supplier.SupplierName}' updated successfully!", 
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            LoadSuppliers();
            ResetToAddMode();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating supplier: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task DeleteSupplierAsync()
    {
        var result = MessageBox.Show(
            $"Are you sure you want to delete supplier '{txtSupplierName.Text}'?\n\nThis action cannot be undone.",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );

        if (result == DialogResult.Yes)
        {
            try
            {
                await _supplierRepo.DeleteAsync(_selectedSupplierId);
                MessageBox.Show("Supplier deleted successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LoadSuppliers();
                ResetToAddMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting supplier: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
        {
            MessageBox.Show("Please enter a supplier name.", "Validation Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSupplierName.Focus();
            return false;
        }

        return true;
    }

    private void SearchSuppliers()
    {
        // Implementation for search functionality
        MessageBox.Show("Search functionality will filter suppliers based on criteria", 
            "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ClearFilters()
    {
        txtSearch.Clear();
        cmbFilterStatus.SelectedIndex = 0;
        LoadSuppliers();
    }

    private void ExportToCSV()
    {
        MessageBox.Show("Export functionality will save suppliers to CSV file", 
            "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Form dragging support
    private void Form_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            NativeMethods.ReleaseCapture();
            NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
        }
    }

    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    }
}
