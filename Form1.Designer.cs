namespace GYM_Management_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            membersToolStripMenuItem = new ToolStripMenuItem();
            trainersToolStripMenuItem = new ToolStripMenuItem();
            suToolStripMenuItem = new ToolStripMenuItem();
            subscriptionsToolStripMenuItem = new ToolStripMenuItem();
            paymentsToolStripMenuItem = new ToolStripMenuItem();
            pnlContent = new Panel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { membersToolStripMenuItem, trainersToolStripMenuItem, suToolStripMenuItem, subscriptionsToolStripMenuItem, paymentsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1084, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // membersToolStripMenuItem
            // 
            membersToolStripMenuItem.Name = "membersToolStripMenuItem";
            membersToolStripMenuItem.Size = new Size(69, 20);
            membersToolStripMenuItem.Text = "Members";
            membersToolStripMenuItem.Click += membersToolStripMenuItem_Click;
            // 
            // trainersToolStripMenuItem
            // 
            trainersToolStripMenuItem.Name = "trainersToolStripMenuItem";
            trainersToolStripMenuItem.Size = new Size(59, 20);
            trainersToolStripMenuItem.Text = "Trainers";
            trainersToolStripMenuItem.Click += trainersToolStripMenuItem_Click;
            // 
            // suToolStripMenuItem
            // 
            suToolStripMenuItem.Name = "suToolStripMenuItem";
            suToolStripMenuItem.Size = new Size(117, 20);
            suToolStripMenuItem.Text = "Membership Plans";
            // 
            // subscriptionsToolStripMenuItem
            // 
            subscriptionsToolStripMenuItem.Name = "subscriptionsToolStripMenuItem";
            subscriptionsToolStripMenuItem.Size = new Size(90, 20);
            subscriptionsToolStripMenuItem.Text = "Subscriptions";
            // 
            // paymentsToolStripMenuItem
            // 
            paymentsToolStripMenuItem.Name = "paymentsToolStripMenuItem";
            paymentsToolStripMenuItem.Size = new Size(71, 20);
            paymentsToolStripMenuItem.Text = "Payments";
            // 
            // pnlContent
            // 
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 24);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1084, 637);
            pnlContent.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 661);
            Controls.Add(pnlContent);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GYM Management System";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem membersToolStripMenuItem;
        private ToolStripMenuItem trainersToolStripMenuItem;
        private ToolStripMenuItem suToolStripMenuItem;
        private ToolStripMenuItem subscriptionsToolStripMenuItem;
        private ToolStripMenuItem paymentsToolStripMenuItem;
        private Panel pnlContent;
    }
}
