
namespace GYM_Management_System
{
    public partial class SubscriptionsForm : Form
    {
        public SubscriptionsForm()
        {
            InitializeComponent();

            SetupSubscriptionsTable();
            LoadSampleData();
            GenerateSubscriptionID();
        }

        private void SetupSubscriptionsTable()
        {
            dgvSubscriptions.Columns.Clear();

            dgvSubscriptions.Columns.Add("SubscriptionID", "Subscription ID");
            dgvSubscriptions.Columns.Add("Member", "Member");
            dgvSubscriptions.Columns.Add("Plan", "Membership Plan");
            dgvSubscriptions.Columns.Add("StartDate", "Start Date");
            dgvSubscriptions.Columns.Add("EndDate", "End Date");
            dgvSubscriptions.Columns.Add("Status", "Status");
        }

        private void LoadSampleData()
        {
            // Sample data for demonstration only

            cmbMember.Items.AddRange(new object[]
            {
                "Member 1",
                "Member 2",
                "Member 3"
            });

            cmbPlan.Items.AddRange(new object[]
            {
                "Basic Fitness",
                "Quarterly Fitness",
                "Half-Year Fitness",
                "Annual Fitness"
            });

            cmbStatus.SelectedItem = "Active";

            dgvSubscriptions.Rows.Add(
                "SUB-001",
                "Member 1",
                "Basic Fitness",
                "01-12-2026",
                "31-12-2026",
                "Active");

            dgvSubscriptions.Rows.Add(
                "SUB-002",
                "Member 2",
                "Quarterly Fitness",
                "01-10-2026",
                "31-12-2026",
                "Active");
        }

        private void GenerateSubscriptionID()
        {
            int nextNumber = dgvSubscriptions.Rows.Count + 1;

            txtSubscriptionID.Text = "SUB-" + nextNumber.ToString("D3");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbMember.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a member.");
                return;
            }

            if (cmbPlan.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a membership plan.");
                return;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a subscription status.");
                return;
            }

            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show(
                    "End date cannot be earlier than start date.",
                    "Invalid Dates",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            dgvSubscriptions.Rows.Add(
                txtSubscriptionID.Text,
                cmbMember.Text,
                cmbPlan.Text,
                dtpStartDate.Value.ToString("dd-MM-yyyy"),
                dtpEndDate.Value.ToString("dd-MM-yyyy"),
                cmbStatus.Text
            );

            MessageBox.Show(
                "Subscription added successfully!",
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
            cmbPlan.SelectedIndex = -1;
            cmbStatus.SelectedItem = "Active";

            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today.AddMonths(1);

            GenerateSubscriptionID();
        }
    }
}
