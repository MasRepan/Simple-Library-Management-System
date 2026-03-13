using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class ViewStudent : Form
    {
        string connectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";
        public ViewStudent()
        {
            InitializeComponent();
        }

        private void load_data()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";

            SqlCommand cmd = new SqlCommand("select * from NewStudent", con);
            DataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            data.DataSource = ds.Tables[0];
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        int s_id;
        Int64 rowsid;
        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ViewStudent_Load(object sender, EventArgs e)
        {
            panel_student.Visible = false;
            load_data();
        }

        private void data_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = data.Rows[e.RowIndex];

            if (!int.TryParse(row.Cells[0].Value?.ToString(), out s_id))
                return;

            s_id = int.Parse(row.Cells[0].Value.ToString());

            panel_student.Visible = true;

            txtSname.Text = row.Cells[1].Value.ToString();
            txtEnroll.Text = row.Cells[2].Value.ToString();
            txtDepart.Text = row.Cells[3].Value.ToString();
            txtSsem.Text = row.Cells[4].Value.ToString();
            txtSmail.Text = row.Cells[5].Value.ToString();
            txtScontact.Text = row.Cells[6].Value.ToString();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            panel_student.Visible = false;
        }

        private void txtStudentname_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            if (txtStudentname.Text != "")
            {
                cmd.CommandText = "select * from NewStudent where student_name LIKE @name";
                cmd.Parameters.AddWithValue("@name", txtStudentname.Text + "%");
            }
            else
            {
                cmd.CommandText = "select * from NewStudent";
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            data.DataSource = ds.Tables[0];
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            txtStudentname.Clear();
            panel_student.Visible = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Data Will Be Updated. COnfirm??", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                String name = txtSname.Text;
                String enroll = txtEnroll.Text;
                String department = txtDepart.Text;
                String sem = txtSsem.Text;
                String mail = txtSmail.Text;
                String contact = txtScontact.Text;

                using (SqlConnection con = new SqlConnection("data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "update NewStudent set student_name = @name, student_enroll = @enroll, student_departement = @department, student_semester = @sem, " +
                        "student_contact = @contact, student_email = @mail where student_id = @id", con);

                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@enroll", enroll);
                    cmd.Parameters.AddWithValue("@department", department);
                    cmd.Parameters.AddWithValue("@sem", sem);
                    cmd.Parameters.AddWithValue("@mail", mail);
                    cmd.Parameters.AddWithValue("@contact", contact);
                    cmd.Parameters.AddWithValue("@id", s_id);

                    cmd.ExecuteNonQuery();
                }

                load_data();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Data Will Be Deleted. Confirm??", "Confirmation Dialog", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "delete from NewStudent where student_id = @id",
                        con);

                    cmd.Parameters.AddWithValue("@id", s_id);

                    cmd.ExecuteNonQuery();
                }

                load_data();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure?", "Are You Sure?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void btnAddstudent_Click(object sender, EventArgs e)
        {
            AddStudent addstudent = new AddStudent();
            addstudent.ShowDialog();
        }
    }
}
