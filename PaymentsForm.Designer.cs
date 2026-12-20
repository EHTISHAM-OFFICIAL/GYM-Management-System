
namespace GYM_Management_System
{
    partial class PaymentsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeading, lblTableHeading;
        private GroupBox grpPaymentInfo;

        private Label lblPaymentID, lblMember, lblSubscription;
        private Label lblAmount, lblPaymentDate, lblPaymentMethod, lblStatus;

        private TextBox txtPaymentID, txtAmount;

        private ComboBox cmbMember, cmbSubscription;
        private ComboBox cmbPaymentMethod, cmbStatus;

        private DateTimePicker dtpPaymentDate;

        private Button btnSave, btnClear, btnClose;

        private DataGridView dgvPayments;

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

            grpPaymentInfo = new GroupBox();

            lblPaymentID = new Label();
            lblMember = new Label();
            lblSubscription = new Label();
            lblAmount = new Label();
            lblPaymentDate = new Label();
            lblPaymentMethod = new Label();
            lblStatus = new Label();

            txtPaymentID = new TextBox();
            txtAmount = new TextBox();

            cmbMember = new ComboBox();
            cmbSubscription = new ComboBox();
            cmbPaymentMethod = new ComboBox();
            cmbStatus = new ComboBox();

            dtpPaymentDate = new DateTimePicker();

            btnSave = new Button();
            btnClear = new Button();
            btnClose = new Button();

            dgvPayments = new DataGridView();

            grpPaymentInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            SuspendLayout();

            // FORM
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 637);
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Name = "PaymentsForm";
            Text = "Payments Management";

            // HEADING
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(25, 18);
            lblHeading.Name = "lblHeading";
            lblHeading.Text = "Payment Management";

            // PAYMENT INFORMATION GROUP
            grpPaymentInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpPaymentInfo.Location = new Point(25, 65);
            grpPaymentInfo.Name = "grpPaymentInfo";
            grpPaymentInfo.Size = new Size(1030, 185);
            grpPaymentInfo.Text = "Payment Information";

            // PAYMENT ID
            lblPaymentID.AutoSize = true;
            lblPaymentID.Font = new Font("Segoe UI", 10F);
            lblPaymentID.Location = new Point(25, 38);
            lblPaymentID.Text = "Payment ID";

            txtPaymentID.Font = new Font("Segoe UI", 10F);
            txtPaymentID.Location = new Point(160, 34);
            txtPaymentID.Size = new Size(300, 25);
            txtPaymentID.Name = "txtPaymentID";
            txtPaymentID.ReadOnly = true;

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

            // SUBSCRIPTION
            lblSubscription.AutoSize = true;
            lblSubscription.Font = new Font("Segoe UI", 10F);
            lblSubscription.Location = new Point(25, 88);
            lblSubscription.Text = "Subscription";

            cmbSubscription.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubscription.Font = new Font("Segoe UI", 10F);
            cmbSubscription.Location = new Point(160, 84);
            cmbSubscription.Size = new Size(300, 25);
            cmbSubscription.Name = "cmbSubscription";

            // AMOUNT
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 10F);
            lblAmount.Location = new Point(530, 88);
            lblAmount.Text = "Amount";

            txtAmount.Font = new Font("Segoe UI", 10F);
            txtAmount.Location = new Point(680, 84);
            txtAmount.Size = new Size(200, 25);
            txtAmount.Name = "txtAmount";

            // PAYMENT DATE
            lblPaymentDate.AutoSize = true;
            lblPaymentDate.Font = new Font("Segoe UI", 10F);
            lblPaymentDate.Location = new Point(25, 138);
            lblPaymentDate.Text = "Payment Date";

            dtpPaymentDate.Font = new Font("Segoe UI", 10F);
            dtpPaymentDate.Location = new Point(160, 134);
            dtpPaymentDate.Size = new Size(200, 25);
            dtpPaymentDate.Name = "dtpPaymentDate";
            dtpPaymentDate.Format = DateTimePickerFormat.Short;

            // PAYMENT METHOD
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI", 10F);
            lblPaymentMethod.Location = new Point(530, 138);
            lblPaymentMethod.Text = "Payment Method";

            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new Font("Segoe UI", 10F);
            cmbPaymentMethod.Location = new Point(680, 134);
            cmbPaymentMethod.Size = new Size(200, 25);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Items.AddRange(new object[]
            {
                "Cash",
                "Card",
                "Bank Transfer"
            });

            // STATUS
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.Location = new Point(890, 88);
            lblStatus.Text = "Status";

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10F);
            cmbStatus.Location = new Point(950, 84);
            cmbStatus.Size = new Size(95, 25);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Items.AddRange(new object[]
            {
                "Paid",
                "Pending",
                "Failed"
            });

            // ADD CONTROLS TO GROUP
            grpPaymentInfo.Controls.Add(lblPaymentID);
            grpPaymentInfo.Controls.Add(txtPaymentID);
            grpPaymentInfo.Controls.Add(lblMember);
            grpPaymentInfo.Controls.Add(cmbMember);
            grpPaymentInfo.Controls.Add(lblSubscription);
            grpPaymentInfo.Controls.Add(cmbSubscription);
            grpPaymentInfo.Controls.Add(lblAmount);
            grpPaymentInfo.Controls.Add(txtAmount);
            grpPaymentInfo.Controls.Add(lblPaymentDate);
            grpPaymentInfo.Controls.Add(dtpPaymentDate);
            grpPaymentInfo.Controls.Add(lblPaymentMethod);
            grpPaymentInfo.Controls.Add(cmbPaymentMethod);
            grpPaymentInfo.Controls.Add(lblStatus);
            grpPaymentInfo.Controls.Add(cmbStatus);

            // SAVE BUTTON
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.Location = new Point(670, 265);
            btnSave.Size = new Size(110, 38);
            btnSave.Text = "Save";
            btnSave.Name = "btnSave";
            btnSave.BackColor = Color.FromArgb(230, 237, 247);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;

            // CLEAR BUTTON
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.Location = new Point(805, 265);
            btnClear.Size = new Size(110, 38);
            btnClear.Text = "Clear";
            btnClear.Name = "btnClear";
            btnClear.BackColor = Color.FromArgb(230, 237, 247);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Click += btnClear_Click;

            // CLOSE BUTTON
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
            lblTableHeading.Text = "Payment Records";

            // DATA GRID VIEW
            dgvPayments.Location = new Point(25, 350);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.Size = new Size(1030, 255);
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.BorderStyle = BorderStyle.FixedSingle;
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToDeleteRows = false;
            dgvPayments.ReadOnly = true;
            dgvPayments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.MultiSelect = false;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.Font = new Font("Segoe UI", 9F);
            dgvPayments.ColumnHeadersHeight = 38;
            dgvPayments.RowTemplate.Height = 32;
            dgvPayments.EnableHeadersVisualStyles = false;

            dgvPayments.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 45, 85);

            dgvPayments.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvPayments.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvPayments.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 225, 245);

            dgvPayments.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvPayments.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 252);

            // ADD CONTROLS TO FORM
            Controls.Add(lblHeading);
            Controls.Add(grpPaymentInfo);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            Controls.Add(lblTableHeading);
            Controls.Add(dgvPayments);

            grpPaymentInfo.ResumeLayout(false);
            grpPaymentInfo.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
