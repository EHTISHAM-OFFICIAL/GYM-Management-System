
namespace GYM_Management_System
{
    public partial class MembershipPlansForm : Form
    {
        public MembershipPlansForm()
        {
            InitializeComponent();
            SetupPlansTable();
            LoadSamplePlans();
        }

        private void SetupPlansTable()
        {
            dgvPlans.Columns.Clear();

            dgvPlans.Columns.Add("PlanName", "Plan Name");
            dgvPlans.Columns.Add("Duration", "Duration");
            dgvPlans.Columns.Add("Fee", "Fee");
            dgvPlans.Columns.Add("Description", "Description");

            dgvPlans.Columns["Fee"].DefaultCellStyle.Format = "N2";
        }

        private void LoadSamplePlans()
        {
            dgvPlans.Rows.Add(
                "Basic Fitness", "1 Month", 2500,
                "Basic gym membership");

            dgvPlans.Rows.Add(
                "Quarterly Fitness", "3 Months", 6500,
                "Three-month membership");

            dgvPlans.Rows.Add(
                "Half-Year Fitness", "6 Months", 12000,
                "Six-month membership");

            dgvPlans.Rows.Add(
                "Annual Fitness", "12 Months", 20000,
                "One-year membership");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlanName.Text))
            {
                MessageBox.Show("Please enter a plan name.");
                return;
            }

            if (!decimal.TryParse(txtFee.Text, out decimal fee) || fee <= 0)
            {
                MessageBox.Show("Please enter a valid fee greater than zero.");
                return;
            }

            if (cmbDuration.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a plan duration.");
                return;
            }

            dgvPlans.Rows.Add(
                txtPlanName.Text.Trim(),
                cmbDuration.Text,
                fee,
                txtDescription.Text.Trim());

            MessageBox.Show(
                "Membership plan added successfully!",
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
            txtPlanName.Clear();
            txtFee.Clear();
            txtDescription.Clear();
            cmbDuration.SelectedIndex = -1;
            txtPlanName.Focus();
        }
    }
}
