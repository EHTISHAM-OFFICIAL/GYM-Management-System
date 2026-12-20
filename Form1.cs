
using System;
using System.Windows.Forms;

namespace GYM_Management_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void membersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            MembersForm membersForm = new MembersForm();

            membersForm.TopLevel = false;
            membersForm.FormBorderStyle = FormBorderStyle.None;
            membersForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(membersForm);

            membersForm.Show();
        }


        private void trainersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            TrainersForm trainersForm = new TrainersForm();

            trainersForm.TopLevel = false;
            trainersForm.FormBorderStyle = FormBorderStyle.None;
            trainersForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(trainersForm);
            trainersForm.Show();
        }

    }
}
