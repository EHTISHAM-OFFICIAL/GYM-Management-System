
namespace GYM_Management_System
{
    partial class TrainersForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeading;
        private GroupBox grpPersonalInfo, grpContactDetails, grpEmploymentInfo;

        private Label lblFirstName, lblLastName, lblDOB, lblGender;
        private Label lblPhone, lblEmail, lblAddress;
        private Label lblSpecialization, lblSalary, lblJoiningDate;

        private TextBox txtFirstName, txtLastName;
        private TextBox txtPhone, txtEmail, txtAddress, txtSalary;

        private ComboBox cmbGender, cmbSpecialization;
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
            grpEmploymentInfo = new GroupBox();
            lblSpecialization = new Label();
            cmbSpecialization = new ComboBox();
            lblSalary = new Label();
            txtSalary = new TextBox();
            lblJoiningDate = new Label();
            dtpJoiningDate = new DateTimePicker();
            btnSave = new Button();
            btnClear = new Button();
            btnClose = new Button();
            grpPersonalInfo.SuspendLayout();
            grpContactDetails.SuspendLayout();
            grpEmploymentInfo.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(25, 18);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(272, 37);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Trainer Registration";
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
            // grpEmploymentInfo
            // 
            grpEmploymentInfo.Controls.Add(lblSpecialization);
            grpEmploymentInfo.Controls.Add(cmbSpecialization);
            grpEmploymentInfo.Controls.Add(lblSalary);
            grpEmploymentInfo.Controls.Add(txtSalary);
            grpEmploymentInfo.Controls.Add(lblJoiningDate);
            grpEmploymentInfo.Controls.Add(dtpJoiningDate);
            grpEmploymentInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpEmploymentInfo.Location = new Point(25, 365);
            grpEmploymentInfo.Name = "grpEmploymentInfo";
            grpEmploymentInfo.Size = new Size(1030, 105);
            grpEmploymentInfo.TabIndex = 3;
            grpEmploymentInfo.TabStop = false;
            grpEmploymentInfo.Text = "Employment Information";
            // 
            // lblSpecialization
            // 
            lblSpecialization.AutoSize = true;
            lblSpecialization.Font = new Font("Segoe UI", 10F);
            lblSpecialization.Location = new Point(25, 43);
            lblSpecialization.Name = "lblSpecialization";
            lblSpecialization.Size = new Size(90, 19);
            lblSpecialization.TabIndex = 0;
            lblSpecialization.Text = "Specialization";
            // 
            // cmbSpecialization
            // 
            cmbSpecialization.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpecialization.Font = new Font("Segoe UI", 10F);
            cmbSpecialization.Items.AddRange(new object[] { "Personal Training", "Weight Training", "Cardio", "Yoga", "CrossFit", "General Fitness" });
            cmbSpecialization.Location = new Point(140, 39);
            cmbSpecialization.Name = "cmbSpecialization";
            cmbSpecialization.Size = new Size(300, 25);
            cmbSpecialization.TabIndex = 1;
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Font = new Font("Segoe UI", 10F);
            lblSalary.Location = new Point(530, 43);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(101, 19);
            lblSalary.TabIndex = 2;
            lblSalary.Text = "Monthly Salary";
            // 
            // txtSalary
            // 
            txtSalary.Font = new Font("Segoe UI", 10F);
            txtSalary.Location = new Point(645, 39);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(200, 25);
            txtSalary.TabIndex = 3;
            // 
            // lblJoiningDate
            // 
            lblJoiningDate.AutoSize = true;
            lblJoiningDate.Font = new Font("Segoe UI", 10F);
            lblJoiningDate.Location = new Point(25, 78);
            lblJoiningDate.Name = "lblJoiningDate";
            lblJoiningDate.Size = new Size(85, 19);
            lblJoiningDate.TabIndex = 4;
            lblJoiningDate.Text = "Joining Date";
            // 
            // dtpJoiningDate
            // 
            dtpJoiningDate.Font = new Font("Segoe UI", 10F);
            dtpJoiningDate.Location = new Point(140, 74);
            dtpJoiningDate.Name = "dtpJoiningDate";
            dtpJoiningDate.Size = new Size(300, 25);
            dtpJoiningDate.TabIndex = 5;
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
            // TrainersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1084, 637);
            Controls.Add(lblHeading);
            Controls.Add(grpPersonalInfo);
            Controls.Add(grpContactDetails);
            Controls.Add(grpEmploymentInfo);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TrainersForm";
            Text = "Trainers Management";
            grpPersonalInfo.ResumeLayout(false);
            grpPersonalInfo.PerformLayout();
            grpContactDetails.ResumeLayout(false);
            grpContactDetails.PerformLayout();
            grpEmploymentInfo.ResumeLayout(false);
            grpEmploymentInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
