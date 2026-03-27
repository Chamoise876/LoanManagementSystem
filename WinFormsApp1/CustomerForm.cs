using System.Text.RegularExpressions;

namespace WinFormsApp1
{
    public class CustomerForm : Form
    {
        private TextBox txtCustomerID    = new();
        private TextBox txtFirstName     = new();
        private TextBox txtLastName      = new();
        private TextBox txtNationalID    = new();
        private TextBox txtPhone         = new();
        private TextBox txtEmail         = new();
        private TextBox txtAddress       = new();
        private ComboBox cboEmployment   = new();
        private TextBox txtMonthlyIncome = new();
        private DataGridView dgvCustomers = new();
        private Button btnSave           = new();
        private Button btnClear          = new();
        private Button btnDelete         = new();

        public CustomerForm()
        {
            InitializeComponent();
            LoadGrid();
        }

        private void InitializeComponent()
        {
            Text      = "Customer Registration";
            Size      = new Size(800, 560);
            BackColor = Color.FromArgb(245, 247, 250);

            var fields = new (string Label, Control Ctrl)[]
            {
                ("Customer ID",         txtCustomerID),
                ("First Name *",        txtFirstName),
                ("Last Name *",         txtLastName),
                ("National ID / TRN *", txtNationalID),
                ("Phone Number *",      txtPhone),
                ("Email *",             txtEmail),
                ("Address *",           txtAddress),
                ("Employment Status",   cboEmployment),
                ("Monthly Income *",    txtMonthlyIncome)
            };

            int y = 10;
            foreach (var (lbl, ctrl) in fields)
            {
                Controls.Add(new Label { Text = lbl, Location = new Point(10, y + 3), AutoSize = true, Font = new Font("Segoe UI", 9) });
                ctrl.Location = new Point(170, y);
                ctrl.Width    = 220;
                ctrl.Font     = new Font("Segoe UI", 10);
                Controls.Add(ctrl);
                y += 34;
            }

            txtCustomerID.Text      = DataStore.NextCustomerID.ToString();
            txtCustomerID.ReadOnly  = true;
            txtCustomerID.BackColor = Color.LightGray;

            cboEmployment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployment.Items.AddRange(new object[] { "Employed", "Self-Employed", "Unemployed", "Retired", "Student" });
            cboEmployment.SelectedIndex = 0;

            btnSave   = MakeButton("Save",   Color.FromArgb(30, 130, 30),  new Point(170, y + 5));
            btnClear  = MakeButton("Clear",  Color.FromArgb(100,100,100),  new Point(265, y + 5));
            btnDelete = MakeButton("Delete", Color.FromArgb(180, 30, 30),  new Point(360, y + 5));
            btnSave.Click   += BtnSave_Click;
            btnClear.Click  += BtnClear_Click;
            btnDelete.Click += BtnDelete_Click;
            Controls.AddRange(new Control[] { btnSave, btnClear, btnDelete });

            dgvCustomers.Location            = new Point(10, y + 45);
            dgvCustomers.Size                = new Size(760, 200);
            dgvCustomers.ReadOnly            = true;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.BackgroundColor     = Color.White;
            dgvCustomers.SelectionChanged   += DgvCustomers_SelectionChanged;
            Controls.Add(dgvCustomers);
        }

        private void LoadGrid()
        {
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = DataStore.Customers.ToList();
        }

        private void DgvCustomers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["CustomerID"].Value);
            var c  = DataStore.Customers.FirstOrDefault(x => x.CustomerID == id);
            if (c == null) return;

            txtCustomerID.Text    = c.CustomerID.ToString();
            txtFirstName.Text     = c.FirstName;
            txtLastName.Text      = c.LastName;
            txtNationalID.Text    = c.NationalID;
            txtPhone.Text         = c.PhoneNumber;
            txtEmail.Text         = c.Email;
            txtAddress.Text       = c.Address;
            cboEmployment.Text    = c.EmploymentStatus;
            txtMonthlyIncome.Text = c.MonthlyIncome.ToString("F2");
        }

        private bool ValidateForm(out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))   { error = "First name is required.";                 return false; }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))    { error = "Last name is required.";                  return false; }
            if (string.IsNullOrWhiteSpace(txtNationalID.Text))  { error = "National ID / TRN is required.";          return false; }
            if (!Regex.IsMatch(txtPhone.Text.Trim(), @"^\d+$")) { error = "Phone number must contain numbers only."; return false; }
            if (!txtEmail.Text.Contains('@') || !txtEmail.Text.Contains('.'))
                                                                  { error = "Invalid email format.";                  return false; }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))     { error = "Address is required.";                    return false; }
            if (!decimal.TryParse(txtMonthlyIncome.Text, out decimal inc))
                                                                  { error = "Monthly income must be a valid number."; return false; }
            if (inc <= 0)                                         { error = "Monthly income must be greater than 0."; return false; }
            return true;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm(out string err))
            { MessageBox.Show(err, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int id       = int.Parse(txtCustomerID.Text);
            var existing = DataStore.Customers.FirstOrDefault(c => c.CustomerID == id);

            var customer = new Customer
            {
                CustomerID       = id,
                FirstName        = txtFirstName.Text.Trim(),
                LastName         = txtLastName.Text.Trim(),
                NationalID       = txtNationalID.Text.Trim(),
                PhoneNumber      = txtPhone.Text.Trim(),
                Email            = txtEmail.Text.Trim(),
                Address          = txtAddress.Text.Trim(),
                EmploymentStatus = cboEmployment.Text,
                MonthlyIncome    = decimal.Parse(txtMonthlyIncome.Text)
            };

            if (existing != null) DataStore.Customers.Remove(existing);
            DataStore.Customers.Add(customer);

            MessageBox.Show("Customer saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            BtnClear_Click(null, EventArgs.Empty);
            LoadGrid();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtCustomerID.Text = DataStore.NextCustomerID.ToString();
            txtFirstName.Clear(); txtLastName.Clear(); txtNationalID.Clear();
            txtPhone.Clear(); txtEmail.Clear(); txtAddress.Clear();
            txtMonthlyIncome.Clear();
            cboEmployment.SelectedIndex = 0;
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            { MessageBox.Show("Please select a customer to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            if (MessageBox.Show("Delete selected customer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["CustomerID"].Value);
                DataStore.Customers.RemoveAll(c => c.CustomerID == id);
                BtnClear_Click(null, EventArgs.Empty);
                LoadGrid();
            }
        }

        private static Button MakeButton(string text, Color back, Point loc)
            => new() { Text = text, Location = loc, Width = 90, BackColor = back, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
    }
}
