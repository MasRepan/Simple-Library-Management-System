namespace Library
{
    partial class IssueBooks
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
            panel1 = new Panel();
            btnExit = new Button();
            btnRefresh = new Button();
            btnSearch = new Button();
            txtEnrollmentno = new TextBox();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            panel2 = new Panel();
            btnIssue = new Button();
            txtStudentmail = new TextBox();
            txtStudentcontact = new TextBox();
            txtStudentsem = new TextBox();
            txtDepartment = new TextBox();
            txtStudentname = new TextBox();
            comboBox1 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Silver;
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(txtEnrollmentno);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(12, 117);
            panel1.Name = "panel1";
            panel1.Size = new Size(294, 438);
            panel1.TabIndex = 1;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(159, 356);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(101, 44);
            btnExit.TabIndex = 24;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(36, 356);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(101, 44);
            btnRefresh.TabIndex = 23;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(79, 266);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(131, 45);
            btnSearch.TabIndex = 22;
            btnSearch.Text = "Search Student";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtEnrollmentno
            // 
            txtEnrollmentno.Location = new Point(24, 219);
            txtEnrollmentno.Name = "txtEnrollmentno";
            txtEnrollmentno.Size = new Size(247, 27);
            txtEnrollmentno.TabIndex = 21;
            txtEnrollmentno.TextChanged += txtEnrollmentno_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_student_64__2_;
            pictureBox1.Location = new Point(79, 39);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(131, 118);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(52, 177);
            label2.Name = "label2";
            label2.Size = new Size(184, 24);
            label2.TabIndex = 0;
            label2.Text = "Enter Enrollment NO";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(btnIssue);
            panel2.Controls.Add(txtStudentmail);
            panel2.Controls.Add(txtStudentcontact);
            panel2.Controls.Add(txtStudentsem);
            panel2.Controls.Add(txtDepartment);
            panel2.Controls.Add(txtStudentname);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(312, 117);
            panel2.Name = "panel2";
            panel2.Size = new Size(642, 438);
            panel2.TabIndex = 2;
            // 
            // btnIssue
            // 
            btnIssue.BackColor = Color.LimeGreen;
            btnIssue.FlatStyle = FlatStyle.Popup;
            btnIssue.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIssue.ForeColor = Color.Transparent;
            btnIssue.Location = new Point(240, 362);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(157, 33);
            btnIssue.TabIndex = 25;
            btnIssue.Text = "Issue Book";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Click += btnIssue_Click;
            // 
            // txtStudentmail
            // 
            txtStudentmail.Location = new Point(215, 205);
            txtStudentmail.Name = "txtStudentmail";
            txtStudentmail.ReadOnly = true;
            txtStudentmail.Size = new Size(406, 27);
            txtStudentmail.TabIndex = 20;
            // 
            // txtStudentcontact
            // 
            txtStudentcontact.Location = new Point(215, 163);
            txtStudentcontact.Name = "txtStudentcontact";
            txtStudentcontact.ReadOnly = true;
            txtStudentcontact.Size = new Size(406, 27);
            txtStudentcontact.TabIndex = 19;
            // 
            // txtStudentsem
            // 
            txtStudentsem.Location = new Point(215, 113);
            txtStudentsem.Name = "txtStudentsem";
            txtStudentsem.ReadOnly = true;
            txtStudentsem.Size = new Size(406, 27);
            txtStudentsem.TabIndex = 18;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(215, 71);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.ReadOnly = true;
            txtDepartment.Size = new Size(406, 27);
            txtDepartment.TabIndex = 17;
            // 
            // txtStudentname
            // 
            txtStudentname.Location = new Point(199, 23);
            txtStudentname.Name = "txtStudentname";
            txtStudentname.ReadOnly = true;
            txtStudentname.Size = new Size(422, 27);
            txtStudentname.TabIndex = 16;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(215, 256);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(406, 28);
            comboBox1.TabIndex = 15;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(215, 301);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(406, 27);
            dateTimePicker1.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Red;
            label10.Location = new Point(124, 398);
            label10.Name = "label10";
            label10.Size = new Size(402, 24);
            label10.TabIndex = 7;
            label10.Text = "Maximum 3 Books Can Be ISSUED To 1 Student";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 10.8F);
            label9.Location = new Point(59, 301);
            label9.Name = "label9";
            label9.Size = new Size(128, 22);
            label9.TabIndex = 6;
            label9.Text = "Book Issue Date";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 10.8F);
            label8.Location = new Point(59, 256);
            label8.Name = "label8";
            label8.Size = new Size(96, 22);
            label8.TabIndex = 5;
            label8.Text = "Book Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 10.8F);
            label7.Location = new Point(59, 210);
            label7.Name = "label7";
            label7.Size = new Size(110, 22);
            label7.TabIndex = 4;
            label7.Text = "Student Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 10.8F);
            label6.Location = new Point(59, 165);
            label6.Name = "label6";
            label6.Size = new Size(128, 22);
            label6.TabIndex = 3;
            label6.Text = "Student Contact";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 10.8F);
            label5.Location = new Point(59, 118);
            label5.Name = "label5";
            label5.Size = new Size(138, 22);
            label5.TabIndex = 2;
            label5.Text = "Student Semester";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 10.8F);
            label4.Location = new Point(59, 71);
            label4.Name = "label4";
            label4.Size = new Size(98, 22);
            label4.TabIndex = 1;
            label4.Text = "Department";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 10.8F);
            label3.Location = new Point(59, 28);
            label3.Name = "label3";
            label3.Size = new Size(114, 22);
            label3.TabIndex = 0;
            label3.Text = "Student Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Calibri", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(407, 33);
            label1.Name = "label1";
            label1.Size = new Size(149, 35);
            label1.TabIndex = 3;
            label1.Text = "Issue Books";
            // 
            // panel3
            // 
            panel3.BackColor = Color.CornflowerBlue;
            panel3.Controls.Add(label1);
            panel3.Location = new Point(12, 8);
            panel3.Name = "panel3";
            panel3.Size = new Size(942, 102);
            panel3.TabIndex = 4;
            panel3.Paint += panel3_Paint;
            // 
            // IssueBooks
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            ClientSize = new Size(966, 562);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "IssueBooks";
            Text = "IssueBooks";
            Load += IssueBooks_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Label label1;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Button btnIssue;
        private Button btnExit;
        private Button btnSearch;
        private TextBox txtStudentmail;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button button4;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox7;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox txtEnrollmentno;
        private TextBox txtSname;
        private Label label10;
        private ComboBox comboBox1;
        private TextBox txtStudentcontact;
        private TextBox txtStudentsem;
        private TextBox txtDepartment;
        private TextBox txtStudentname;
        private Button btnRefresh;
    }
}