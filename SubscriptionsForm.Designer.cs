
namespace GYM_Management_System
{
    partial class SubscriptionsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeading, lblTableHeading;
        private GroupBox grpSubscriptionInfo;

        private Label lblSubscriptionID, lblMember, lblPlan;
        private Label lblStartDate, lblEndDate, lblStatus;

        private TextBox txtSubscriptionID;

        private ComboBox cmbMember, cmbPlan, cmbStatus;

        private DateTimePicker dtpStartDate, dtpEndDate;

        private Button btnSave, btnClear, btnClose;

        private DataGridView dgvSubscriptions;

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

            grpSubscriptionInfo = new GroupBox();

            lblSubscriptionID = new Label();
            lblMember = new Label();
            lblPlan = new Label();
            lblStartDate = new Label();
            lblEndDate = new Label();
            lblStatus = new Label();

            txtSubscriptionID = new TextBox();

            cmbMember = new ComboBox();
            cmbPlan = new ComboBox();
            cmbStatus = new ComboBox();

            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();

            btnSave = new Button();
            btnClear = new Button();
            btnClose = new Button();

            dgvSubscriptions = new DataGridView();

            grpSubscriptionInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).BeginInit();
            SuspendLayout();

            // FORM
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 637);
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Name = "SubscriptionsForm";
            Text = "Subscriptions Management";

            // HEADING
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(25, 18);
            lblHeading.Name = "lblHeading";
            lblHeading.Text = "Subscription Management";

            // SUBSCRIPTION GROUP
            grpSubscriptionInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpSubscriptionInfo.Location = new Point(25, 65);
            grpSubscriptionInfo.Name = "grpSubscriptionInfo";
            grpSubscriptionInfo.Size = new Size(1030, 185);
            grpSubscriptionInfo.Text = "Subscription Information";

            // SUBSCRIPTION ID
            lblSubscriptionID.AutoSize = true;
            lblSubscriptionID.Font = new Font("Segoe UI", 10F);
            lblSubscriptionID.Location = new Point(25, 38);
            lblSubscriptionID.Text = "Subscription ID";

            txtSubscriptionID.Font = new Font("Segoe UI", 10F);
            txtSubscriptionID.Location = new Point(160, 34);
            txtSubscriptionID.Size = new Size(300, 25);
            txtSubscriptionID.Name = "txtSubscriptionID";
            txtSubscriptionID.ReadOnly = true;

            // MEMBER
            lblMember.AutoSize = true;
            lblMember.Font = new Font("Segoe UI", 10F);
            lblMember.Location = new Point(530, 38);
            lblMember.Text = "Member";

            cmbMember.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMember.Font = new Font("Segoe UI", 10F);
            cmbMember.Location = new Point(680, 34);
            cmbMember.Size = new Size(300, 25);
            cmbMember.Name = "cmbMember";

            // PLAN
            lblPlan.AutoSize = true;
            lblPlan.Font = new Font("Segoe UI", 10F);
            lblPlan.Location = new Point(25, 88);
            lblPlan.Text = "Membership Plan";

            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.Font = new Font("Segoe UI", 10F);
            cmbPlan.Location = new Point(160, 84);
            cmbPlan.Size = new Size(300, 25);
            cmbPlan.Name = "cmbPlan";

            // START DATE
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI", 10F);
            lblStartDate.Location = new Point(530, 88);
            lblStartDate.Text = "Start Date";

            dtpStartDate.Font = new Font("Segoe UI", 10F);
            dtpStartDate.Location = new Point(680, 84);
            dtpStartDate.Size = new Size(200, 25);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Format = DateTimePickerFormat.Short;

            // END DATE
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Segoe UI", 10F);
            lblEndDate.Location = new Point(25, 138);
            lblEndDate.Text = "End Date";

            dtpEndDate.Font = new Font("Segoe UI", 10F);
            dtpEndDate.Location = new Point(160, 134);
            dtpEndDate.Size = new Size(200, 25);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Format = DateTimePickerFormat.Short;

            // STATUS
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.Location = new Point(530, 138);
            lblStatus.Text = "Status";

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10F);
            cmbStatus.Location = new Point(680, 134);
            cmbStatus.Size = new Size(200, 25);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Items.AddRange(new object[]
            {
                "Active", "Expired", "Cancelled"
            });

            // ADD GROUP CONTROLS
            grpSubscriptionInfo.Controls.Add(lblSubscriptionID);
            grpSubscriptionInfo.Controls.Add(txtSubscriptionID);
            grpSubscriptionInfo.Controls.Add(lblMember);
            grpSubscriptionInfo.Controls.Add(cmbMember);
            grpSubscriptionInfo.Controls.Add(lblPlan);
            grpSubscriptionInfo.Controls.Add(cmbPlan);
            grpSubscriptionInfo.Controls.Add(lblStartDate);
            grpSubscriptionInfo.Controls.Add(dtpStartDate);
            grpSubscriptionInfo.Controls.Add(lblEndDate);
            grpSubscriptionInfo.Controls.Add(dtpEndDate);
            grpSubscriptionInfo.Controls.Add(lblStatus);
            grpSubscriptionInfo.Controls.Add(cmbStatus);

            // BUTTONS
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.Location = new Point(670, 265);
            btnSave.Size = new Size(110, 38);
            btnSave.Text = "Save";
            btnSave.Name = "btnSave";
            btnSave.BackColor = Color.FromArgb(230, 237, 247);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;

            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.Location = new Point(805, 265);
            btnClear.Size = new Size(110, 38);
            btnClear.Text = "Clear";
            btnClear.Name = "btnClear";
            btnClear.BackColor = Color.FromArgb(230, 237, 247);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Click += btnClear_Click;

            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.Location = new Point(940, 265);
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
            lblTableHeading.Text = "Subscription Records";

            // DATA GRID VIEW
            dgvSubscriptions.Location = new Point(25, 350);
            dgvSubscriptions.Name = "dgvSubscriptions";
            dgvSubscriptions.Size = new Size(1030, 255);
            dgvSubscriptions.BackgroundColor = Color.White;
            dgvSubscriptions.BorderStyle = BorderStyle.FixedSingle;
            dgvSubscriptions.AllowUserToAddRows = false;
            dgvSubscriptions.AllowUserToDeleteRows = false;
            dgvSubscriptions.ReadOnly = true;
            dgvSubscriptions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubscriptions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvSubscriptions.MultiSelect = false;
            dgvSubscriptions.RowHeadersVisible = false;
            dgvSubscriptions.Font = new Font("Segoe UI", 9F);
            dgvSubscriptions.ColumnHeadersHeight = 38;
            dgvSubscriptions.RowTemplate.Height = 32;
            dgvSubscriptions.EnableHeadersVisualStyles = false;

            dgvSubscriptions.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 45, 85);

            dgvSubscriptions.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvSubscriptions.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvSubscriptions.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 225, 245);

            dgvSubscriptions.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvSubscriptions.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 252);

            // ADD TO FORM
            Controls.Add(lblHeading);
            Controls.Add(grpSubscriptionInfo);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            Controls.Add(lblTableHeading);
            Controls.Add(dgvSubscriptions);

            grpSubscriptionInfo.ResumeLayout(false);
            grpSubscriptionInfo.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
