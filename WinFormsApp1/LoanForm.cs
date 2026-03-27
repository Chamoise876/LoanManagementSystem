namespace WinFormsApp1
{
    public class LoanForm : Form
    {
        private TextBox      txtLoanID       = new();
        private ComboBox     cboCustomer     = new();
        private TextBox      txtLoanAmount   = new();
        private TextBox      txtInterestRate = new();
        private TextBox      txtLoanTerm     = new();
        private DateTimePicker dtpAppDate    = new();
        private ComboBox     cboStatus       = new();
        private DataGridView dgvLoans        = new();
        private Button btnSave               = new();
        private Button btnClear              = new();
        private Button btnDelete             = new();

        public LoanForm()
        {
            InitializeComponent();
            LoadCustomerCombo();
            LoadGrid();
        }

        private void InitializeComponent()
        {
            Text      = "Loan Application";
            Size      = new Size(800, 560);
            BackColor = Color.FromArgb(245, 247, 250);

            var fields = new (string Label, Control Ctrl)[]
            {
                ("Loan ID",                txtLoanID),
                ("Customer *",             cboCustomer),
                ("Loan Amount *",          txtLoanAmount),
                ("Interest Rate (%) *",    txtInterestRate),
                ("Loan Term (Months) *",   txtLoanTerm),
                ("Application Date *",     dtpAppDate),
                ("Status *",               cboStatus)
            };

            int y = 10;
            foreach (var (lbl, ctrl) in fields)
            {
                Controls.Add(new Label { Text = lbl, Location = new Point(10, y + 3), AutoSize = true, Font = new Font("Segoe UI", 9) });
                ctrl.Location = new Point(200, y);
                ctrl.Width    = 200;
                ctrl.Font     = new Font("Segoe UI", 10);
                Controls.Add(ctrl);
                y += 34;
            }

            txtLoanID.Text      = DataStore.NextLoanID.ToString();
            txtLoanID.ReadOnly  = true;
            txtLoanID.BackColor = Color.LightGray;

            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "-- Select Status --", "Pending", "Active", "Paid", "Defaulted" });
            cboStatus.SelectedIndex = 0;

            dtpAppDate.Format  = DateTimePickerFormat.Short;
            dtpAppDate.MaxDate = DateTime.Today;

            btnSave   = MakeButton("Save",   Color.FromArgb(30,130,30),   new Point(200, y + 5));
            btnClear  = MakeButton("Clear",  Color.FromArgb(100,100,100), new Point(295, y + 5));
            btnDelete = MakeButton("Delete", Color.FromArgb(180,30,30),   new Point(390, y + 5));
            btnSave.Click   += BtnSave_Click;
            btnClear.Click  += BtnClear_Click;
            btnDelete.Click += BtnDelete_Click;
            Controls.AddRange(new Control[] { btnSave, btnClear, btnDelete });

            dgvLoans.Location            = new Point(10, y + 45);
            dgvLoans.Size                = new Size(760, 200);
            dgvLoans.ReadOnly            = true;
            dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoans.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;
            dgvLoans.BackgroundColor     = Color.White;
            dgvLoans.SelectionChanged   += DgvLoans_SelectionChanged;
            Controls.Add(dgvLoans);
        }

        private void LoadCustomerCombo()
        {
            cboCustomer.Items.Clear();
            cboCustomer.Items.Add("-- Select Customer --");
            foreach (var c in DataStore.Customers)
                cboCustomer.Items.Add($"{c.CustomerID} – {c.FullName}");
            cboCustomer.SelectedIndex = 0;
        }

        private void LoadGrid()
        {
            dgvLoans.DataSource = null;
            dgvLoans.DataSource = DataStore.Loans.ToList();
        }

        private void DgvLoans_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvLoans.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvLoans.SelectedRows[0].Cells["LoanID"].Value);
            var l  = DataStore.Loans.FirstOrDefault(x => x.LoanID == id);
            if (l == null) return;

            txtLoanID.Text       = l.LoanID.ToString();
            txtLoanAmount.Text   = l.LoanAmount.ToString("F2");
            txtInterestRate.Text = l.InterestRate.ToString("F2");
            txtLoanTerm.Text     = l.LoanTermMonths.ToString();
            dtpAppDate.Value     = l.ApplicationDate;
            cboStatus.Text       = l.Status;

            var match = cboCustomer.Items.Cast<object>()
                .FirstOrDefault(o => o.ToString()!.StartsWith(l.CustomerID.ToString()));
            if (match != null) cboCustomer.SelectedItem = match;
        }

        private bool ValidateForm(out string error)
        {
            error = "";
            if (cboCustomer.SelectedIndex == 0)                            { error = "Please select a customer.";                    return false; }
            if (!decimal.TryParse(txtLoanAmount.Text, out decimal amt))    { error = "Loan amount must be a valid number.";          return false; }
            if (amt <= 0)                                                   { error = "Loan amount must be greater than zero.";      return false; }
            if (!decimal.TryParse(txtInterestRate.Text, out decimal rate)) { error = "Interest rate must be a valid number.";       return false; }
            if (rate <= 0)                                                  { error = "Interest rate must be greater than zero.";    return false; }
            if (!int.TryParse(txtLoanTerm.Text, out int term) || term <= 0){ error = "Loan term must be a positive number.";        return false; }
            if (dtpAppDate.Value.Date > DateTime.Today)                    { error = "Application date cannot be in the future.";   return false; }
            if (cboStatus.SelectedIndex == 0)                              { error = "Please select a status.";                     return false; }
            return true;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm(out string err))
            { MessageBox.Show(err, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int custID   = int.Parse(cboCustomer.Text.Split('–')[0].Trim());
            var cust     = DataStore.Customers.First(c => c.CustomerID == custID);
            int id       = int.Parse(txtLoanID.Text);
            decimal amt  = decimal.Parse(txtLoanAmount.Text);
            var existing = DataStore.Loans.FirstOrDefault(l => l.LoanID == id);

            var loan = new Loan
            {
                LoanID           = id,
                CustomerID       = custID,
                CustomerName     = cust.FullName,
                LoanAmount       = amt,
                InterestRate     = decimal.Parse(txtInterestRate.Text),
                LoanTermMonths   = int.Parse(txtLoanTerm.Text),
                ApplicationDate  = dtpAppDate.Value,
                Status           = cboStatus.Text,
                RemainingBalance = existing?.RemainingBalance ?? amt
            };

            if (existing != null) DataStore.Loans.Remove(existing);
            DataStore.Loans.Add(loan);

            MessageBox.Show("Loan saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            BtnClear_Click(null, EventArgs.Empty);
            LoadGrid();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtLoanID.Text = DataStore.NextLoanID.ToString();
            cboCustomer.SelectedIndex = 0;
            txtLoanAmount.Clear(); txtInterestRate.Clear(); txtLoanTerm.Clear();
            dtpAppDate.Value = DateTime.Today;
            cboStatus.SelectedIndex = 0;
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvLoans.SelectedRows.Count == 0)
            { MessageBox.Show("Please select a loan to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            if (MessageBox.Show("Delete selected loan?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvLoans.SelectedRows[0].Cells["LoanID"].Value);
                DataStore.Loans.RemoveAll(l => l.LoanID == id);
                BtnClear_Click(null, EventArgs.Empty);
                LoadGrid();
            }
        }

        private static Button MakeButton(string text, Color back, Point loc)
            => new() { Text = text, Location = loc, Width = 90, BackColor = back, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
    }
}
