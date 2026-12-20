
namespace GYM_Management_System
{
    partial class MembersForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeading;
        private GroupBox grpPersonalInfo, grpContactDetails, grpMembershipInfo;

        private Label lblFirstName, lblLastName, lblDOB, lblGender;
        private Label lblPhone, lblEmail, lblAddress;
        private Label lblMembershipPlan, lblJoiningDate;

        private TextBox txtFirstName, txtLastName;
        private TextBox txtPhone, txtEmail, txtAddress;

        private ComboBox cmbGender, cmbMembershipPlan;
        private DateTimePicker dtpDOB, dtpJoiningDate;

        private Button btnSave, btnClear, btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new Label();
            grpPersonalInfo = new GroupBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblDOB = new Label();
            dtpDOB = new DateTimePicker();
            lblGender = new Label();
            cmbGender = new ComboBox();
            grpContactDetails = new GroupBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            grpMembershipInfo = new GroupBox();
            lblMembershipPlan = new Label();
            cmbMembershipPlan = new ComboBox();
            lblJoiningDate = new Label();
            dtpJoiningDate = new DateTimePicker();
            btnSave = new Button();
            btnClear = new Button();
            btnClose = new Button();
            grpPersonalInfo.SuspendLayout();
            grpContactDetails.SuspendLayout();
            grpMembershipInfo.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(25, 18);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(291, 37);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Member Registration";
            // 
            // grpPersonalInfo
            // 
            grpPersonalInfo.Controls.Add(lblFirstName);
            grpPersonalInfo.Controls.Add(txtFirstName);
            grpPersonalInfo.Controls.Add(lblLastName);
            grpPersonalInfo.Controls.Add(txtLastName);
            grpPersonalInfo.Controls.Add(lblDOB);
            grpPersonalInfo.Controls.Add(dtpDOB);
            grpPersonalInfo.Controls.Add(lblGender);
            grpPersonalInfo.Controls.Add(cmbGender);
            grpPersonalInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpPersonalInfo.Location = new Point(25, 65);
            grpPersonalInfo.Name = "grpPersonalInfo";
            grpPersonalInfo.Size = new Size(1030, 145);
            grpPersonalInfo.TabIndex = 1;
            grpPersonalInfo.TabStop = false;
            grpPersonalInfo.Text = "Personal Information";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 10F);
            lblFirstName.Location = new Point(25, 38);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(75, 19);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 10F);
            txtFirstName.Location = new Point(140, 34);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(300, 25);
            txtFirstName.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 10F);
            lblLastName.Location = new Point(530, 38);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(74, 19);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 10F);
            txtLastName.Location = new Point(645, 34);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(300, 25);
            txtLastName.TabIndex = 3;
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Font = new Font("Segoe UI", 10F);
            lblDOB.Location = new Point(25, 91);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(87, 19);
            lblDOB.TabIndex = 4;
            lblDOB.Text = "Date of Birth";
            // 
            // dtpDOB
            // 
            dtpDOB.Font = new Font("Segoe UI", 10F);
            dtpDOB.Location = new Point(140, 87);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(300, 25);
            dtpDOB.TabIndex = 5;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 10F);
            lblGender.Location = new Point(530, 91);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(54, 19);
            lblGender.TabIndex = 6;
            lblGender.Text = "Gender";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Font = new Font("Segoe UI", 10F);
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.Location = new Point(645, 87);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(200, 25);
            cmbGender.TabIndex = 7;
            // 
            // grpContactDetails
            // 
            grpContactDetails.Controls.Add(lblPhone);
            grpContactDetails.Controls.Add(txtPhone);
            grpContactDetails.Controls.Add(lblEmail);
            grpContactDetails.Controls.Add(txtEmail);
            grpContactDetails.Controls.Add(lblAddress);
            grpContactDetails.Controls.Add(txtAddress);
            grpContactDetails.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpContactDetails.Location = new Point(25, 220);
            grpContactDetails.Name = "grpContactDetails";
            grpContactDetails.Size = new Size(1030, 135);
            grpContactDetails.TabIndex = 2;
            grpContactDetails.TabStop = false;
            grpContactDetails.Text = "Contact Details";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F);
            lblPhone.Location = new Point(25, 38);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(102, 19);
            lblPhone.TabIndex = 0;
            lblPhone.Text = "Phone Number";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(140, 34);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(300, 25);
            txtPhone.TabIndex = 1;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(530, 38);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(94, 19);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(645, 34);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 25);
            txtEmail.TabIndex = 3;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 10F);
            lblAddress.Location = new Point(25, 88);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(58, 19);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 10F);
            txtAddress.Location = new Point(140, 84);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(805, 25);
            txtAddress.TabIndex = 5;
            // 
            // grpMembershipInfo
            // 
            grpMembershipInfo.Controls.Add(lblMembershipPlan);
            grpMembershipInfo.Controls.Add(cmbMembershipPlan);
            grpMembershipInfo.Controls.Add(lblJoiningDate);
            grpMembershipInfo.Controls.Add(dtpJoiningDate);
            grpMembershipInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpMembershipInfo.Location = new Point(25, 365);
            grpMembershipInfo.Name = "grpMembershipInfo";
            grpMembershipInfo.Size = new Size(1030, 105);
            grpMembershipInfo.TabIndex = 3;
            grpMembershipInfo.TabStop = false;
            grpMembershipInfo.Text = "Membership Information";
            // 
            // lblMembershipPlan
            // 
            lblMembershipPlan.AutoSize = true;
            lblMembershipPlan.Font = new Font("Segoe UI", 10F);
            lblMembershipPlan.Location = new Point(25, 43);
            lblMembershipPlan.Name = "lblMembershipPlan";
            lblMembershipPlan.Size = new Size(116, 19);
            lblMembershipPlan.TabIndex = 0;
            lblMembershipPlan.Text = "Membership Plan";
            // 
            // cmbMembershipPlan
            // 
            cmbMembershipPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembershipPlan.Font = new Font("Segoe UI", 10F);
            cmbMembershipPlan.Items.AddRange(new object[] { "Monthly", "Quarterly", "Half Yearly", "Yearly" });
            cmbMembershipPlan.Location = new Point(160, 39);
            cmbMembershipPlan.Name = "cmbMembershipPlan";
            cmbMembershipPlan.Size = new Size(280, 25);
            cmbMembershipPlan.TabIndex = 1;
            // 
            // lblJoiningDate
            // 
            lblJoiningDate.AutoSize = true;
            lblJoiningDate.Font = new Font("Segoe UI", 10F);
            lblJoiningDate.Location = new Point(530, 43);
            lblJoiningDate.Name = "lblJoiningDate";
            lblJoiningDate.Size = new Size(85, 19);
            lblJoiningDate.TabIndex = 2;
            lblJoiningDate.Text = "Joining Date";
            // 
            // dtpJoiningDate
            // 
            dtpJoiningDate.Font = new Font("Segoe UI", 10F);
            dtpJoiningDate.Location = new Point(645, 39);
            dtpJoiningDate.Name = "dtpJoiningDate";
            dtpJoiningDate.Size = new Size(300, 25);
            dtpJoiningDate.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(230, 237, 247);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.Location = new Point(670, 500);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(230, 237, 247);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.Location = new Point(805, 500);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 38);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(230, 237, 247);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.Location = new Point(940, 500);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 38);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // MembersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1084, 637);
            Controls.Add(lblHeading);
            Controls.Add(grpPersonalInfo);
            Controls.Add(grpContactDetails);
            Controls.Add(grpMembershipInfo);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MembersForm";
            Text = "Members Management";
            grpPersonalInfo.ResumeLayout(false);
            grpPersonalInfo.PerformLayout();
            grpContactDetails.ResumeLayout(false);
            grpContactDetails.PerformLayout();
            grpMembershipInfo.ResumeLayout(false);
            grpMembershipInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
