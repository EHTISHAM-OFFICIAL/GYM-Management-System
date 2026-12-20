
namespace GYM_Management_System
{
    partial class MembersForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHeading = new Label();
            grpPersonalInfo = new GroupBox();
            cmbGender = new ComboBox();
            dtpDOB = new DateTimePicker();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            grpContactDetails = new GroupBox();
            txtAddress = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            grpMembershipInfo = new GroupBox();
            cmbMembershipPlan = new ComboBox();
            dtpJoiningDate = new DateTimePicker();
            label9 = new Label();
            label8 = new Label();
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
            lblHeading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(25, 20);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(256, 32);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Member Registration";
            // 
            // grpPersonalInfo
            // 
            grpPersonalInfo.Controls.Add(cmbGender);
            grpPersonalInfo.Controls.Add(dtpDOB);
            grpPersonalInfo.Controls.Add(txtLastName);
            grpPersonalInfo.Controls.Add(txtFirstName);
            grpPersonalInfo.Controls.Add(label4);
            grpPersonalInfo.Controls.Add(label3);
            grpPersonalInfo.Controls.Add(label2);
            grpPersonalInfo.Controls.Add(label1);
            grpPersonalInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grpPersonalInfo.Location = new Point(25, 70);
            grpPersonalInfo.Name = "grpPersonalInfo";
            grpPersonalInfo.Size = new Size(790, 190);
            grpPersonalInfo.TabIndex = 1;
            grpPersonalInfo.TabStop = false;
            grpPersonalInfo.Text = "Personal Information";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Font = new Font("Segoe UI", 9.75F);
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(113, 147);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(150, 25);
            cmbGender.TabIndex = 0;
            // 
            // dtpDOB
            // 
            dtpDOB.Font = new Font("Segoe UI", 9.75F);
            dtpDOB.Location = new Point(113, 104);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(231, 25);
            dtpDOB.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 9.75F);
            txtLastName.Location = new Point(113, 64);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(150, 25);
            txtLastName.TabIndex = 2;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9.75F);
            txtFirstName.Location = new Point(113, 24);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(150, 25);
            txtFirstName.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F);
            label4.Location = new Point(25, 153);
            label4.Name = "label4";
            label4.Size = new Size(51, 17);
            label4.TabIndex = 4;
            label4.Text = "Gender";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F);
            label3.Location = new Point(24, 110);
            label3.Name = "label3";
            label3.Size = new Size(81, 17);
            label3.TabIndex = 5;
            label3.Text = "Date of Birth";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.Location = new Point(25, 70);
            label2.Name = "label2";
            label2.Size = new Size(70, 17);
            label2.TabIndex = 6;
            label2.Text = "Last Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F);
            label1.Location = new Point(25, 30);
            label1.Name = "label1";
            label1.Size = new Size(71, 17);
            label1.TabIndex = 7;
            label1.Text = "First Name";
            // 
            // grpContactDetails
            // 
            grpContactDetails.Controls.Add(txtAddress);
            grpContactDetails.Controls.Add(txtEmail);
            grpContactDetails.Controls.Add(txtPhone);
            grpContactDetails.Controls.Add(label7);
            grpContactDetails.Controls.Add(label6);
            grpContactDetails.Controls.Add(label5);
            grpContactDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grpContactDetails.Location = new Point(25, 287);
            grpContactDetails.Name = "grpContactDetails";
            grpContactDetails.Size = new Size(790, 141);
            grpContactDetails.TabIndex = 2;
            grpContactDetails.TabStop = false;
            grpContactDetails.Text = "Contact Details";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 9.75F);
            txtAddress.Location = new Point(127, 98);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(280, 25);
            txtAddress.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 9.75F);
            txtEmail.Location = new Point(127, 60);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 25);
            txtEmail.TabIndex = 1;
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 9.75F);
            txtPhone.Location = new Point(127, 22);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 25);
            txtPhone.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F);
            label7.Location = new Point(25, 101);
            label7.Name = "label7";
            label7.Size = new Size(56, 17);
            label7.TabIndex = 5;
            label7.Text = "Address";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F);
            label6.Location = new Point(25, 63);
            label6.Name = "label6";
            label6.Size = new Size(91, 17);
            label6.TabIndex = 4;
            label6.Text = "Email Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F);
            label5.Location = new Point(24, 25);
            label5.Name = "label5";
            label5.Size = new Size(96, 17);
            label5.TabIndex = 3;
            label5.Text = "Phone Number";
            // 
            // grpMembershipInfo
            // 
            grpMembershipInfo.Controls.Add(cmbMembershipPlan);
            grpMembershipInfo.Controls.Add(dtpJoiningDate);
            grpMembershipInfo.Controls.Add(label9);
            grpMembershipInfo.Controls.Add(label8);
            grpMembershipInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grpMembershipInfo.Location = new Point(25, 455);
            grpMembershipInfo.Name = "grpMembershipInfo";
            grpMembershipInfo.Size = new Size(790, 110);
            grpMembershipInfo.TabIndex = 3;
            grpMembershipInfo.TabStop = false;
            grpMembershipInfo.Text = "Membership Information";
            // 
            // cmbMembershipPlan
            // 
            cmbMembershipPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembershipPlan.Font = new Font("Segoe UI", 9.75F);
            cmbMembershipPlan.FormattingEnabled = true;
            cmbMembershipPlan.Items.AddRange(new object[] { "Monthly", "Quarterly", "Half Yearly", "Yearly" });
            cmbMembershipPlan.Location = new Point(142, 28);
            cmbMembershipPlan.Name = "cmbMembershipPlan";
            cmbMembershipPlan.Size = new Size(150, 25);
            cmbMembershipPlan.TabIndex = 0;
            // 
            // dtpJoiningDate
            // 
            dtpJoiningDate.Font = new Font("Segoe UI", 9.75F);
            dtpJoiningDate.Location = new Point(142, 65);
            dtpJoiningDate.Name = "dtpJoiningDate";
            dtpJoiningDate.Size = new Size(231, 25);
            dtpJoiningDate.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F);
            label9.Location = new Point(25, 71);
            label9.Name = "label9";
            label9.Size = new Size(80, 17);
            label9.TabIndex = 3;
            label9.Text = "Joining Date";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F);
            label8.Location = new Point(25, 31);
            label8.Name = "label8";
            label8.Size = new Size(110, 17);
            label8.TabIndex = 2;
            label8.Text = "Membership Plan";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(520, 584);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 30);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(740, 584);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 30);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(630, 584);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 30);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // MembersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1531, 881);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(grpMembershipInfo);
            Controls.Add(grpContactDetails);
            Controls.Add(grpPersonalInfo);
            Controls.Add(lblHeading);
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

        #endregion

        private Label lblHeading;
        private GroupBox grpPersonalInfo;
        private ComboBox cmbGender;
        private DateTimePicker dtpDOB;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;

        private GroupBox grpContactDetails;
        private TextBox txtAddress;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private Label label7;
        private Label label6;
        private Label label5;

        private GroupBox grpMembershipInfo;
        private ComboBox cmbMembershipPlan;
        private DateTimePicker dtpJoiningDate;
        private Label label9;
        private Label label8;

        private Button btnSave;
        private Button btnClear;
        private Button btnClose;
    }
}
