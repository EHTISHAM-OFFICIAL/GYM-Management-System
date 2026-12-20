
namespace GYM_Management_System
{
    public partial class PaymentsForm : Form
    {
        public PaymentsForm()
        {
            InitializeComponent();

            SetupPaymentsTable();
            LoadSampleData();
            GeneratePaymentID();
        }

        private void SetupPaymentsTable()
        {
            dgvPayments.Columns.Clear();

            dgvPayments.Columns.Add("PaymentID", "Payment ID");
            dgvPayments.Columns.Add("Member", "Member");
            dgvPayments.Columns.Add("Subscription", "Subscription");
            dgvPayments.Columns.Add("Amount", "Amount (Rs.)");
            dgvPayments.Columns.Add("PaymentDate", "Payment Date");
            dgvPayments.Columns.Add("PaymentMethod", "Payment Method");
            dgvPayments.Columns.Add("Status", "Status");
        }

        private void LoadSampleData()
        {
            // Demo dropdown values only

            cmbMember.Items.AddRange(new object[]
            {
                "Member 1",
                "Member 2",
                "Member 3"
            });

            cmbSubscription.Items.AddRange(new object[]
            {
                "SUB-001",
                "SUB-002"
            });

            cmbPaymentMethod.Items.AddRange(new object[]
            {
                "Cash",
                "Card",
                "Bank Transfer"
            });

            cmbStatus.Items.AddRange(new object[]
            {
                "Paid",
                "Pending",
                "Failed"
            });

            // Sample payment records

            dgvPayments.Rows.Add(
                "PAY-001",
                "Member 1",
                "SUB-001",
                "2500.00",
                "01-12-2026",
                "Cash",
                "Paid");

            dgvPayments.Rows.Add(
                "PAY-002",
                "Member 2",
                "SUB-002",
                "6500.00",
                "05-12-2026",
                "Card",
                "Paid");
        }

        private void GeneratePaymentID()
        {
            int nextNumber = dgvPayments.Rows.Count + 1;

            txtPaymentID.Text = "PAY-" + nextNumber.ToString("D3");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbMember.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a member.");
                return;
            }

            if (cmbSubscription.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a subscription.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please enter the payment amount.");
                txtAmount.Focus();
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount)
                || amount <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid amount greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();
                return;
            }

            if (cmbPaymentMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a payment status.");
                return;
            }

            dgvPayments.Rows.Add(
                txtPaymentID.Text,
                cmbMember.Text,
                cmbSubscription.Text,
                amount.ToString("N2"),
                dtpPaymentDate.Value.ToString("dd-MM-yyyy"),
                cmbPaymentMethod.Text,
                cmbStatus.Text
            );

            MessageBox.Show(
                "Payment recorded successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ClearFields()
        {
            cmbMember.SelectedIndex = -1;
            cmbSubscription.SelectedIndex = -1;
            cmbPaymentMethod.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;

            txtAmount.Clear();

            dtpPaymentDate.Value = DateTime.Today;

            GeneratePaymentID();
        }
    }
}
