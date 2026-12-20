
namespace GYM_Management_System
{
    partial class MembershipPlansForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeading, lblTableHeading;
        private GroupBox grpPlanInfo;

        private Label lblPlanName, lblFee, lblDuration, lblDescription;

        private TextBox txtPlanName, txtFee, txtDescription;
        private ComboBox cmbDuration;

        private Button btnSave, btnClear, btnClose;
        private DataGridView dgvPlans;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new Label();
            lblTableHeading = new Label();

            grpPlanInfo = new GroupBox();

            lblPlanName = new Label();
            lblFee = new Label();
            lblDuration = new Label();
            lblDescription = new Label();

            txtPlanName = new TextBox();
            txtFee = new TextBox();
            txtDescription = new TextBox();

            cmbDuration = new ComboBox();

            btnSave = new Button();
            btnClear = new Button();
            btnClose = new Button();

            dgvPlans = new DataGridView();

            grpPlanInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlans).BeginInit();
            SuspendLayout();

            // FORM
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 637);
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Name = "MembershipPlansForm";
            Text = "Membership Plans";

            // HEADING
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(25, 18);
            lblHeading.Name = "lblHeading";
            lblHeading.Text = "Membership Plans";

            // PLAN INFORMATION GROUP
            grpPlanInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpPlanInfo.Location = new Point(25, 65);
            grpPlanInfo.Name = "grpPlanInfo";
            grpPlanInfo.Size = new Size(1030, 175);
            grpPlanInfo.Text = "Plan Information";

            lblPlanName.AutoSize = true;
            lblPlanName.Font = new Font("Segoe UI", 10F);
            lblPlanName.Location = new Point(25, 40);
            lblPlanName.Text = "Plan Name";

            txtPlanName.Font = new Font("Segoe UI", 10F);
            txtPlanName.Location = new Point(160, 36);
            txtPlanName.Size = new Size(300, 25);
            txtPlanName.Name = "txtPlanName";

            lblFee.AutoSize = true;
            lblFee.Font = new Font("Segoe UI", 10F);
            lblFee.Location = new Point(530, 40);
            lblFee.Text = "Membership Fee";

            txtFee.Font = new Font("Segoe UI", 10F);
            txtFee.Location = new Point(680, 36);
            txtFee.Size = new Size(300, 25);
            txtFee.Name = "txtFee";

            lblDuration.AutoSize = true;
            lblDuration.Font = new Font("Segoe UI", 10F);
            lblDuration.Location = new Point(25, 91);
            lblDuration.Text = "Duration";

            cmbDuration.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDuration.Font = new Font("Segoe UI", 10F);
            cmbDuration.Location = new Point(160, 87);
            cmbDuration.Size = new Size(300, 25);
            cmbDuration.Name = "cmbDuration";
            cmbDuration.Items.AddRange(new object[]
            {
                "1 Month", "3 Months", "6 Months", "12 Months"
            });

            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.Location = new Point(530, 91);
            lblDescription.Text = "Description";

            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(680, 87);
            txtDescription.Size = new Size(300, 55);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";

            grpPlanInfo.Controls.Add(lblPlanName);
            grpPlanInfo.Controls.Add(txtPlanName);
            grpPlanInfo.Controls.Add(lblFee);
            grpPlanInfo.Controls.Add(txtFee);
            grpPlanInfo.Controls.Add(lblDuration);
            grpPlanInfo.Controls.Add(cmbDuration);
            grpPlanInfo.Controls.Add(lblDescription);
            grpPlanInfo.Controls.Add(txtDescription);

            // BUTTONS
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.Location = new Point(670, 255);
            btnSave.Size = new Size(110, 38);
            btnSave.Text = "Save";
            btnSave.Name = "btnSave";
            btnSave.BackColor = Color.FromArgb(230, 237, 247);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;

            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.Location = new Point(805, 255);
            btnClear.Size = new Size(110, 38);
            btnClear.Text = "Clear";
            btnClear.Name = "btnClear";
            btnClear.BackColor = Color.FromArgb(230, 237, 247);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Click += btnClear_Click;

            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.Location = new Point(940, 255);
            btnClose.Size = new Size(110, 38);
            btnClose.Text = "Close";
            btnClose.Name = "btnClose";
            btnClose.BackColor = Color.FromArgb(230, 237, 247);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Click += btnClose_Click;

            // TABLE HEADING
            lblTableHeading.AutoSize = true;
            lblTableHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTableHeading.ForeColor = Color.DarkBlue;
            lblTableHeading.Location = new Point(25, 315);
            lblTableHeading.Name = "lblTableHeading";
            lblTableHeading.Text = "Available Membership Plans";

            // DATA GRID VIEW
            dgvPlans.Location = new Point(25, 350);
            dgvPlans.Name = "dgvPlans";
            dgvPlans.Size = new Size(1030, 255);
            dgvPlans.BackgroundColor = Color.White;
            dgvPlans.BorderStyle = BorderStyle.FixedSingle;
            dgvPlans.AllowUserToAddRows = false;
            dgvPlans.AllowUserToDeleteRows = false;
            dgvPlans.ReadOnly = true;
            dgvPlans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlans.MultiSelect = false;
            dgvPlans.RowHeadersVisible = false;
            dgvPlans.Font = new Font("Segoe UI", 10F);
            dgvPlans.ColumnHeadersHeight = 38;
            dgvPlans.RowTemplate.Height = 32;
            dgvPlans.EnableHeadersVisualStyles = false;

            dgvPlans.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 45, 85);

            dgvPlans.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvPlans.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvPlans.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 225, 245);

            dgvPlans.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvPlans.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 252);

            // ADD TO FORM
            Controls.Add(lblHeading);
            Controls.Add(grpPlanInfo);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            Controls.Add(lblTableHeading);
            Controls.Add(dgvPlans);

            grpPlanInfo.ResumeLayout(false);
            grpPlanInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlans).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
