using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void dashboard_Load(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE WANT TO EXIT?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void addNewBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddBooks addbook = new AddBooks();
            addbook.Show();
        }

        private void viewBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewBook viewbook = new ViewBook();
            viewbook.Show();
        }

        private void addStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddStudent addstudents = new AddStudent();
            addstudents.Show();
        }

        private void viewStudentInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewStudent views = new ViewStudent();
            views.Show();
        }

        private void issueBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IssueBooks issue = new IssueBooks();
            issue.Show();
        }

        private void returnBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Returnbook rb = new Returnbook();
            rb.Show();
        }

        private void completeBookDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Completebook cb = new Completebook();
            cb.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AddBooks ab = new AddBooks();
            ab.ShowDialog();
        }

        private void btnAddbooks_Click(object sender, EventArgs e)
        {
            AddBooks ab = new AddBooks();
            ab.ShowDialog();
        }

        private void panel2_Click(object sender, EventArgs e)
        {
            AddBooks ab = new AddBooks();
            ab.ShowDialog();
        }

        private void panel3_Click(object sender, EventArgs e)
        {
            ViewBook vb = new ViewBook();
            vb.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ViewBook vb = new ViewBook();
            vb.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE WANT TO EXIT?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pbStudent_Click(object sender, EventArgs e)
        {
            ViewStudent vs = new ViewStudent();
            vs.ShowDialog();
        }

        private void pnStudent_Click(object sender, EventArgs e)
        {
            ViewStudent vs = new ViewStudent();
            vs.ShowDialog();
        }

        private void pnLoans_Click(object sender, EventArgs e)
        {
            IssueBooks ib = new IssueBooks();
            ib.ShowDialog();
        }

        private void pbLoans_Click(object sender, EventArgs e)
        {
            IssueBooks ib = new IssueBooks();
            ib.ShowDialog();
        }

        private void pnReturn_Click(object sender, EventArgs e)
        {
            Returnbook rb = new Returnbook();
            rb.ShowDialog();
        }

        private void pbReturn_Click(object sender, EventArgs e)
        {
            Returnbook rb = new Returnbook();
            rb.ShowDialog();
        }

        private void pnLd_Click(object sender, EventArgs e)
        {
            Completebook cb = new Completebook();
            cb.ShowDialog();
        }

        private void pbLd_Click(object sender, EventArgs e)
        {
            Completebook cb = new Completebook();
            cb.ShowDialog();
        }
    }
}
