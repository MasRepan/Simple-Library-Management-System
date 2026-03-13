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
    public partial class ViewBook : Form
    {
        string connectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";

        public ViewBook()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";

            SqlCommand cmd = new SqlCommand("select * from NewBook", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            dataGridView1.DataSource = ds.Tables[0];
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ViewBook_Load(object sender, EventArgs e)
        {
            panel2.Visible = false;
            LoadData();
        }

        int bid;
        Int64 rowid;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            if (!int.TryParse(row.Cells[0].Value?.ToString(), out bid))
                return;

            bid = int.Parse(row.Cells[0].Value.ToString());

            panel2.Visible = true;

            txtName.Text = row.Cells[1].Value.ToString();
            txtAuthor.Text = row.Cells[2].Value.ToString();
            txtPublication.Text = row.Cells[3].Value.ToString();
            txtPDate.Text = row.Cells[4].Value.ToString();
            txtPrice.Text = row.Cells[5].Value.ToString();
            txtQuantity.Text = row.Cells[6].Value.ToString();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
        }

        private void txtBookname_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            if (txtBookname.Text != "")
            {
                cmd.CommandText = "select * from NewBook where b_name LIKE @name";
                cmd.Parameters.AddWithValue("@name", txtBookname.Text + "%");
            }
            else
            {
                cmd.CommandText = "select * from NewBook";
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            dataGridView1.DataSource = ds.Tables[0];
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtBookname.Clear();
            panel2.Visible = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Data Will Be Updated. Confirm?", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                String b_name = txtName.Text;
                String b_author = txtAuthor.Text;
                String b_publication = txtPublication.Text;
                String b_date = txtPDate.Text;
                Int64 b_price = Int64.Parse(txtPrice.Text);
                Int64 b_quantity = Int64.Parse(txtQuantity.Text);

                using (SqlConnection con = new SqlConnection("data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE NewBook SET b_name=@name, b_author=@author, b_publication=@pub, b_date=@date, b_price=@price, b_quantity=@qty WHERE b_id=@id",
                        con);

                    cmd.Parameters.AddWithValue("@name", b_name);
                    cmd.Parameters.AddWithValue("@author", b_author);
                    cmd.Parameters.AddWithValue("@pub", b_publication);
                    cmd.Parameters.AddWithValue("@date", b_date);
                    cmd.Parameters.AddWithValue("@price", b_price);
                    cmd.Parameters.AddWithValue("@qty", b_quantity);
                    cmd.Parameters.AddWithValue("@id", bid);

                    cmd.ExecuteNonQuery();
                }

                LoadData();
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Data Will Be Deleted. Confirm?", "Confirmation Dialog", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM NewBook WHERE b_id=@id",
                        con);

                    cmd.Parameters.AddWithValue("@id", bid);

                    cmd.ExecuteNonQuery();
                }

                LoadData();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure?", "Are You Sure?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddBooks ab = new AddBooks();
            ab.ShowDialog();
        }
    }
}
