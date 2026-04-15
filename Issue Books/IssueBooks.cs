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
    public partial class IssueBooks : Form
    {
        public IssueBooks()
        {
            InitializeComponent();
        }

        private void IssueBooks_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";

            con.Open();

            SqlCommand cmd = new SqlCommand("Select b_name from NewBook", con);
            SqlDataReader sdr = cmd.ExecuteReader();

            while (sdr.Read())
            {
                comboBox1.Items.Add(sdr["b_name"].ToString());
            }

            sdr.Close();
            con.Close();
        }

        int count;

        private void btnSearch_Click(object sender, EventArgs e)
        {

            if (txtEnrollmentno.Text != "")
            {
                String e_id = txtEnrollmentno.Text;
                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandText = "select * from NewStudent where student_enroll = '" + e_id + "'";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet dataSet = new DataSet();
                da.Fill(dataSet);

                cmd.CommandText = "select count (std_enroll) from IRBook where std_enroll = '" + e_id + "'";
                SqlDataAdapter DA1 = new SqlDataAdapter(cmd);
                DataSet DS1 = new DataSet();
                DA1.Fill(DS1);

                count = int.Parse(DS1.Tables[0].Rows[0][0].ToString());


                if (dataSet.Tables[0].Rows.Count != 0)
                {
                    txtStudentname.Text = dataSet.Tables[0].Rows[0][1].ToString();
                    txtDepartment.Text = dataSet.Tables[0].Rows[0][3].ToString();
                    txtStudentsem.Text = dataSet.Tables[0].Rows[0][4].ToString();
                    txtStudentcontact.Text = dataSet.Tables[0].Rows[0][5].ToString();
                    txtStudentmail.Text = dataSet.Tables[0].Rows[0][6].ToString();
                }
                else
                {
                    txtStudentname.Clear();
                    txtDepartment.Clear();
                    txtStudentsem.Clear();
                    txtStudentcontact.Clear();
                    txtStudentmail.Clear();
                    MessageBox.Show("Invalid Enrollment No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (txtStudentname.Text != "")
            {
                if (comboBox1.SelectedIndex != -1 && count <= 2)
                {
                    String enroll = txtEnrollmentno.Text;
                    String sname = txtStudentname.Text;
                    String depart = txtDepartment.Text;
                    String sem = txtStudentsem.Text;
                    String contact = txtStudentcontact.Text;
                    String mail = txtStudentmail.Text;
                    String bookname = comboBox1.Text;
                    String bookissuedate = dateTimePicker1.Text;

                    String e_id = txtEnrollmentno.Text;
                    SqlConnection con = new SqlConnection();
                    con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandText = "insert into IRBook(std_enroll,std_name,std_dep,std_sem,std_contact,std_email,book_name,book_issue_date) values ('" + enroll + "','" + sname + "','" + depart + "','" + sem + "','" + contact + "','" + mail + "','" + bookname + "','" + bookissuedate + "')";
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Book Issued", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Select Book. OR Maximum Number of Books Has Been ISSUED", "No B", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Enter Valid Enrollment No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtEnrollmentno_TextChanged(object sender, EventArgs e)
        {
            if (txtEnrollmentno.Text == "")
            {
                txtStudentname.Clear();
                txtDepartment.Clear();
                txtStudentsem.Clear();
                txtStudentcontact.Clear();
                txtStudentmail.Clear();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtEnrollmentno.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE WANT TO EXIT?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
