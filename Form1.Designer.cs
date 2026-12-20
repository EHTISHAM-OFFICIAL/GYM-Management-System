
namespace GYM_Management_System
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            membersToolStripMenuItem = new ToolStripMenuItem();
            trainersToolStripMenuItem = new ToolStripMenuItem();
            membershipPlansToolStripMenuItem = new ToolStripMenuItem();
            subscriptionsToolStripMenuItem = new ToolStripMenuItem();
            paymentsToolStripMenuItem = new ToolStripMenuItem();
            pnlContent = new Panel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { membersToolStripMenuItem, trainersToolStripMenuItem, membershipPlansToolStripMenuItem, subscriptionsToolStripMenuItem, paymentsToolStripMenuItem });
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
            // membershipPlansToolStripMenuItem
            // 
            membershipPlansToolStripMenuItem.Name = "membershipPlansToolStripMenuItem";
            membershipPlansToolStripMenuItem.Size = new Size(117, 20);
            membershipPlansToolStripMenuItem.Text = "Membership Plans";
            membershipPlansToolStripMenuItem.Click += membershipPlansToolStripMenuItem_Click;
            // 
            // subscriptionsToolStripMenuItem
            // 
            subscriptionsToolStripMenuItem.Name = "subscriptionsToolStripMenuItem";
            subscriptionsToolStripMenuItem.Size = new Size(90, 20);
            subscriptionsToolStripMenuItem.Text = "Subscriptions";
            subscriptionsToolStripMenuItem.Click += subscriptionsToolStripMenuItem_Click;
            // 
            // paymentsToolStripMenuItem
            // 
            paymentsToolStripMenuItem.Name = "paymentsToolStripMenuItem";
            paymentsToolStripMenuItem.Size = new Size(71, 20);
            paymentsToolStripMenuItem.Text = "Payments";
            paymentsToolStripMenuItem.Click += paymentsToolStripMenuItem_Click;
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
        private ToolStripMenuItem membershipPlansToolStripMenuItem;
        private ToolStripMenuItem subscriptionsToolStripMenuItem;
        private ToolStripMenuItem paymentsToolStripMenuItem;
        private Panel pnlContent;
    }
}
