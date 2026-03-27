namespace WinFormsApp1
{
    public class ReportsForm : Form
    {
        private ComboBox      cboReportType = new();
        private TextBox       txtSearch     = new();
        private DateTimePicker dtpFrom      = new();
        private DateTimePicker dtpTo        = new();
        private DataGridView  dgvReport     = new();
        private Button        btnGenerate   = new();
        private Button        btnSearch     = new();
        private Label         lblStatus     = new();

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text      = "Reports";
            Size      = new Size(820, 540);
            BackColor = Color.FromArgb(245, 247, 250);

            Controls.Add(new Label { Text = "Report Type *:", Location = new Point(10, 15), AutoSize = true, Font = new Font("Segoe UI", 9) });
            cboReportType.Location      = new Point(140, 12);
            cboReportType.Width         = 200;
            cboReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReportType.Font          = new Font("Segoe UI", 10);
            cboReportType.Items.AddRange(new object[] { "-- Select Report --", "All Customers", "All Loans", "All Payments", "Active Loans" });
            cboReportType.SelectedIndex = 0;
            Controls.Add(cboReportType);

            Controls.Add(new Label { Text = "Search:", Location = new Point(10, 55), AutoSize = true, Font = new Font("Segoe UI", 9) });
            txtSearch.Location = new Point(140, 52);
            txtSearch.Width    = 200;
            txtSearch.Font     = new Font("Segoe UI", 10);
            Controls.Add(txtSearch);

            Controls.Add(new Label { Text = "Date From:", Location = new Point(360, 55), AutoSize = true, Font = new Font("Segoe UI", 9) });
            dtpFrom.Location = new Point(450, 52);
            dtpFrom.Width    = 130;
            dtpFrom.Format   = DateTimePickerFormat.Short;
            dtpFrom.Value    = DateTime.Today.AddMonths(-1);
            Controls.Add(dtpFrom);

            Controls.Add(new Label { Text = "Date To:", Location = new Point(590, 55), AutoSize = true, Font = new Font("Segoe UI", 9) });
            dtpTo.Location = new Point(660, 52);
            dtpTo.Width    = 130;
            dtpTo.Format   = DateTimePickerFormat.Short;
            dtpTo.Value    = DateTime.Today;
            Controls.Add(dtpTo);

            btnGenerate.Text      = "Generate";
            btnGenerate.Location  = new Point(140, 90);
            btnGenerate.Width     = 100;
            btnGenerate.BackColor = Color.FromArgb(30, 80, 160);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGenerate.Click    += BtnGenerate_Click;
            Controls.Add(btnGenerate);

            btnSearch.Text      = "Search";
            btnSearch.Location  = new Point(245, 90);
            btnSearch.Width     = 100;
            btnSearch.BackColor = Color.FromArgb(100, 100, 100);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSearch.Click    += BtnSearch_Click;
            Controls.Add(btnSearch);

            lblStatus.Location  = new Point(10, 130);
            lblStatus.AutoSize  = true;
            lblStatus.ForeColor = Color.DarkBlue;
            lblStatus.Font      = new Font("Segoe UI", 9, FontStyle.Italic);
            Controls.Add(lblStatus);

            dgvReport.Location            = new Point(10, 155);
            dgvReport.Size                = new Size(780, 340);
            dgvReport.ReadOnly            = true;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor     = Color.White;
            Controls.Add(dgvReport);
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            if (cboReportType.SelectedIndex == 0)
            { MessageBox.Show("Please select a report type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            switch (cboReportType.Text)
            {
                case "All Customers": BindData(DataStore.Customers.Cast<object>().ToList()); break;
                case "All Loans":     BindData(DataStore.Loans.Cast<object>().ToList());     break;
                case "All Payments":  BindData(DataStore.Payments.Cast<object>().ToList());  break;
                case "Active Loans":  BindData(DataStore.Loans.Where(l => l.Status == "Active").Cast<object>().ToList()); break;
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            { MessageBox.Show("Please enter a value to search.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cboReportType.SelectedIndex == 0)
            { MessageBox.Show("Please select a report type first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string q = txtSearch.Text.Trim().ToLower();
            List<object> results = cboReportType.Text switch
            {
                "All Customers" => DataStore.Customers
                    .Where(c => c.FullName.ToLower().Contains(q) || c.Email.ToLower().Contains(q) || c.NationalID.Contains(q))
                    .Cast<object>().ToList(),
                "All Loans" or "Active Loans" => DataStore.Loans
                    .Where(l => l.CustomerName.ToLower().Contains(q) || l.Status.ToLower().Contains(q))
                    .Cast<object>().ToList(),
                _ => new List<object>()
            };

            BindData(results);
        }

        private void BindData(List<object> data)
        {
            lblStatus.Text       = data.Count == 0 ? "⚠  No records found." : $"✅  {data.Count} record(s) found.";
            dgvReport.DataSource = null;
            if (data.Count > 0) dgvReport.DataSource = data;
        }
    }
}
