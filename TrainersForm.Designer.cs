namespace GYM_Management_System
{
    partial class TrainersForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeading = new Label();
            grpPersonalInfo = new GroupBox();
            dateTimePicker1 = new DateTimePicker();
            cmbGender = new ComboBox();
            textBox1 = new TextBox();
            txtFirstName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            grpPersonalInfo.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(25, 20);
            lblHeading.Margin = new Padding(6, 0, 6, 0);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(240, 32);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Trainer Registration";
            // 
            // grpPersonalInfo
            // 
            grpPersonalInfo.Controls.Add(dateTimePicker1);
            grpPersonalInfo.Controls.Add(cmbGender);
            grpPersonalInfo.Controls.Add(textBox1);
            grpPersonalInfo.Controls.Add(txtFirstName);
            grpPersonalInfo.Controls.Add(label4);
            grpPersonalInfo.Controls.Add(label3);
            grpPersonalInfo.Controls.Add(label2);
            grpPersonalInfo.Controls.Add(label1);
            grpPersonalInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPersonalInfo.Location = new Point(25, 70);
            grpPersonalInfo.Name = "grpPersonalInfo";
            grpPersonalInfo.Size = new Size(790, 174);
            grpPersonalInfo.TabIndex = 1;
            grpPersonalInfo.TabStop = false;
            grpPersonalInfo.Text = "Personal Information";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(118, 132);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(231, 25);
            dateTimePicker1.TabIndex = 3;
            // 
            // cmbGender
            // 
            cmbGender.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(118, 98);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(152, 25);
            cmbGender.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(118, 61);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(152, 25);
            textBox1.TabIndex = 1;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(118, 27);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(152, 25);
            txtFirstName.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(25, 138);
            label4.Name = "label4";
            label4.Size = new Size(81, 17);
            label4.TabIndex = 0;
            label4.Text = "Date of Birth";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(25, 101);
            label3.Name = "label3";
            label3.Size = new Size(51, 17);
            label3.TabIndex = 0;
            label3.Text = "Gender";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 64);
            label2.Name = "label2";
            label2.Size = new Size(70, 17);
            label2.TabIndex = 0;
            label2.Text = "Last Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 30);
            label1.Name = "label1";
            label1.Size = new Size(71, 17);
            label1.TabIndex = 0;
            label1.Text = "First Name";
            // 
            // TrainersForm
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1604, 881);
            Controls.Add(grpPersonalInfo);
            Controls.Add(lblHeading);
            Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(6);
            Name = "TrainersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trainers Management";
            grpPersonalInfo.ResumeLayout(false);
            grpPersonalInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private GroupBox grpPersonalInfo;
        private TextBox txtFirstName;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private ComboBox cmbGender;
        private TextBox textBox1;
    }
}