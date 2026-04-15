using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Returnbook : Form
    {
        public Returnbook()
        {
            InitializeComponent();
        }

        private void btnSrc_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText = "select * from IRBook where std_enroll = '" + txtEnroll.Text + "' and book_return_date is null";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count != 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
            }
            else
            {
                MessageBox.Show("Id Not Found Or No Book Has Been Issued", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dataGridView1.DataSource = null;
            }
        }


        String Bname;
        String Bdate;
        Int64 rowid;

        private void txtEnroll_TextChanged(object sender, EventArgs e)
        {
            panel2.Visible = false;
            dataGridView1 = null;
        }

        private void Returnbook_Load_1(object sender, EventArgs e)
        {
            panel2.Visible = false;
            txtEnroll.Clear();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE WANT TO EXIT?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells["id"].Value != DBNull.Value)
                {
                    panel2.Visible = true;

                    rowid = Convert.ToInt64(row.Cells["id"].Value);
                    txtBname.Text = row.Cells["book_name"].Value.ToString();
                    txtIssuedate.Text = row.Cells["book_issue_date"].Value.ToString();
                }
            }
        }

        private void btnReturn_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("data source=PRINCEE\\SQLEXPRESS; database=library; integrated security=True"))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "update IRBook set book_return_date = @date where std_enroll = @enroll and id = @id",
                    con);

                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@enroll", txtEnroll.Text);
                cmd.Parameters.AddWithValue("@id", rowid);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Book Returned Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            panel2.Visible = false;
            btnSrc_Click(null, null); // refresh grid
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            txtEnroll.Clear();
        }
    }
}
