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
    public partial class AddStudent : Form
    {
        public AddStudent()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtStudentname.Text != "" && txtEnroll.Text != "" && txtDepartement.Text != "" && txtStudentsmt.Text != "" && txtEmail.Text != "" && txtContact.Text != "")
            {
                String name = txtStudentname.Text;
                String enroll = txtEnroll.Text;
                String department = txtDepartement.Text;
                String sem = txtStudentsmt.Text;
                String mail = txtEmail.Text;
                String contact = txtContact.Text;

                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source = PRINCEE\\SQLEXPRESS; database = library;integrated security=True";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                con.Open();
                cmd.CommandText = "insert into NewStudent(student_name,student_enroll,student_departement,student_semester,student_email,student_contact) values ('" + name + "','" + enroll + "','" + department + "','" + sem + "','" + mail + "','" + contact + "')";
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Data Saved", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtStudentname.Clear();
                txtEnroll.Clear();
                txtDepartement.Clear();
                txtStudentsmt.Clear();
                txtEmail.Clear();
                txtContact.Clear();
            }
            else
            {
                MessageBox.Show("Empty Field Not Allowed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);


            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("ARE YOU SURE WANT TO CANCEL?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
