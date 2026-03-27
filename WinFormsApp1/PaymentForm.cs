namespace WinFormsApp1
{
    public class PaymentForm : Form
    {
        private TextBox       txtPaymentID   = new();
        private ComboBox      cboLoan        = new();
        private DateTimePicker dtpPaymentDate = new();
        private TextBox       txtAmountPaid  = new();
        private TextBox       txtRemainingBal = new();
        private DataGridView  dgvPayments    = new();
        private Button btnSave               = new();
        private Button btnClear              = new();

        public PaymentForm()
        {
            InitializeComponent();
            LoadLoanCombo();
            LoadGrid();
        }

        private void InitializeComponent()
        {
            Text      = "Payment Entry";
            Size      = new Size(800, 520);
            BackColor = Color.FromArgb(245, 247, 250);

            var fields = new (string Label, Control Ctrl)[]
            {
                ("Payment ID",        txtPaymentID),
                ("Loan *",            cboLoan),
                ("Payment Date *",    dtpPaymentDate),
                ("Amount Paid *",     txtAmountPaid),
                ("Remaining Balance", txtRemainingBal)
            };

            int y = 10;
            foreach (var (lbl, ctrl) in fields)
            {
                Controls.Add(new Label { Text = lbl, Location = new Point(10, y + 3), AutoSize = true, Font = new Font("Segoe UI", 9) });
                ctrl.Location = new Point(180, y);
                ctrl.Width    = 220;
                ctrl.Font     = new Font("Segoe UI", 10);
                Controls.Add(ctrl);
                y += 34;
            }

            txtPaymentID.Text      = DataStore.NextPaymentID.ToString();
            txtPaymentID.ReadOnly  = true;
            txtPaymentID.BackColor = Color.LightGray;

            txtRemainingBal.ReadOnly  = true;
            txtRemainingBal.BackColor = Color.LightGray;

            cboLoan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoan.SelectionChangeCommitted += CboLoan_Changed;

            dtpPaymentDate.Format  = DateTimePickerFormat.Short;
            dtpPaymentDate.MaxDate = DateTime.Today;

            btnSave  = MakeButton("Save",  Color.FromArgb(30,130,30),   new Point(180, y + 5));
            btnClear = MakeButton("Clear", Color.FromArgb(100,100,100), new Point(275, y + 5));
            btnSave.Click  += BtnSave_Click;
            btnClear.Click += BtnClear_Click;
            Controls.AddRange(new Control[] { btnSave, btnClear });

            dgvPayments.Location            = new Point(10, y + 45);
            dgvPayments.Size                = new Size(760, 190);
            dgvPayments.ReadOnly            = true;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.BackgroundColor     = Color.White;
            Controls.Add(dgvPayments);
        }

        private void LoadLoanCombo()
        {
            cboLoan.Items.Clear();
            cboLoan.Items.Add("-- Select Loan --");
            foreach (var l in DataStore.Loans.Where(l => l.Status == "Active"))
                cboLoan.Items.Add($"{l.LoanID} – {l.CustomerName} (Bal: {l.RemainingBalance:C})");
            cboLoan.SelectedIndex = 0;
        }

        private void CboLoan_Changed(object? sender, EventArgs e)
        {
            if (cboLoan.SelectedIndex == 0) { txtRemainingBal.Text = ""; return; }
            int loanId = int.Parse(cboLoan.Text.Split('–')[0].Trim());
            var loan   = DataStore.Loans.FirstOrDefault(l => l.LoanID == loanId);
            if (loan != null) txtRemainingBal.Text = loan.RemainingBalance.ToString("F2");
        }

        private void LoadGrid()
        {
            dgvPayments.DataSource = null;
            dgvPayments.DataSource = DataStore.Payments.ToList();
        }

        private bool ValidateForm(out string error, out decimal amount, out Loan? loan)
        {
            error = ""; amount = 0; loan = null;
            if (cboLoan.SelectedIndex == 0)                              { error = "Please select a loan.";                           return false; }
            if (!decimal.TryParse(txtAmountPaid.Text, out amount))       { error = "Payment amount must be numeric.";                 return false; }
            if (amount <= 0)                                             { error = "Payment amount must be greater than zero.";       return false; }
            if (dtpPaymentDate.Value.Date > DateTime.Today)              { error = "Payment date cannot be in the future.";           return false; }

            int loanId = int.Parse(cboLoan.Text.Split('–')[0].Trim());
            loan = DataStore.Loans.FirstOrDefault(l => l.LoanID == loanId);
            if (loan != null && amount > loan.RemainingBalance)          { error = "Payment cannot exceed remaining loan balance.";   return false; }
            return true;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm(out string err, out decimal amount, out Loan? loan))
            { MessageBox.Show(err, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            loan!.RemainingBalance -= amount;
            if (loan.RemainingBalance <= 0) loan.Status = "Paid";

            DataStore.Payments.Add(new Payment
            {
                PaymentID        = DataStore.NextPaymentID,
                LoanID           = loan.LoanID,
                PaymentDate      = dtpPaymentDate.Value,
                AmountPaid       = amount,
                RemainingBalance = loan.RemainingBalance
            });

            MessageBox.Show($"Payment recorded. Remaining balance: {loan.RemainingBalance:C}", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            BtnClear_Click(null, EventArgs.Empty);
            LoadLoanCombo();
            LoadGrid();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtPaymentID.Text     = DataStore.NextPaymentID.ToString();
            cboLoan.SelectedIndex = 0;
            dtpPaymentDate.Value  = DateTime.Today;
            txtAmountPaid.Clear();
            txtRemainingBal.Text  = "";
        }

        private static Button MakeButton(string text, Color back, Point loc)
            => new() { Text = text, Location = loc, Width = 90, BackColor = back, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
    }
}
