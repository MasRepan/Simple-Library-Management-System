namespace Library
{
    partial class ViewStudent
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
            button1 = new Button();
            btnRefresh = new Button();
            txtBookname = new TextBox();
            label2 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            data = new DataGridView();
            panel_student = new Panel();
            txtSsem = new TextBox();
            txtSmail = new TextBox();
            txtScontact = new TextBox();
            btnCancel = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            txtDepart = new TextBox();
            txtEnroll = new TextBox();
            txtSname = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label9 = new Label();
            label10 = new Label();
            button2 = new Button();
            btn_refresh = new Button();
            txtStudentname = new TextBox();
            label4 = new Label();
            panel3 = new Panel();
            label3 = new Label();
            btnAddstudent = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)data).BeginInit();
            panel_student.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Calibri", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Transparent;
            button1.Location = new Point(689, -62);
            button1.Name = "button1";
            button1.Size = new Size(82, 27);
            button1.TabIndex = 8;
            button1.Text = "Exit";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Image = Properties.Resources.icons8_refresh_30;
            btnRefresh.Location = new Point(536, -61);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(40, 30);
            btnRefresh.TabIndex = 10;
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // txtBookname
            // 
            txtBookname.Location = new Point(336, -59);
            txtBookname.Name = "txtBookname";
            txtBookname.Size = new Size(194, 27);
            txtBookname.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(223, -59);
            label2.Name = "label2";
            label2.Size = new Size(107, 24);
            label2.TabIndex = 7;
            label2.Text = "Name Book";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Red;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, -160);
            panel1.Name = "panel1";
            panel1.Size = new Size(801, 95);
            panel1.TabIndex = 6;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_book_shelf_100;
            pictureBox1.Location = new Point(273, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(99, 95);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(369, 30);
            label1.Name = "label1";
            label1.Size = new Size(157, 38);
            label1.TabIndex = 0;
            label1.Text = "View Book";
            // 
            // data
            // 
            data.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            data.Location = new Point(12, 148);
            data.Name = "data";
            data.RowHeadersWidth = 51;
            data.Size = new Size(759, 280);
            data.TabIndex = 13;
            data.CellClick += data_CellClick;
            data.CellContentClick += data_CellContentClick;
            // 
            // panel_student
            // 
            panel_student.BackColor = Color.Gray;
            panel_student.Controls.Add(txtSsem);
            panel_student.Controls.Add(txtSmail);
            panel_student.Controls.Add(txtScontact);
            panel_student.Controls.Add(btnCancel);
            panel_student.Controls.Add(btnDelete);
            panel_student.Controls.Add(btnUpdate);
            panel_student.Controls.Add(txtDepart);
            panel_student.Controls.Add(txtEnroll);
            panel_student.Controls.Add(txtSname);
            panel_student.Controls.Add(label8);
            panel_student.Controls.Add(label7);
            panel_student.Controls.Add(label6);
            panel_student.Controls.Add(label5);
            panel_student.Controls.Add(label9);
            panel_student.Controls.Add(label10);
            panel_student.Location = new Point(12, 434);
            panel_student.Name = "panel_student";
            panel_student.Size = new Size(759, 311);
            panel_student.TabIndex = 14;
            // 
            // txtSsem
            // 
            txtSsem.Location = new Point(558, 43);
            txtSsem.Name = "txtSsem";
            txtSsem.Size = new Size(172, 27);
            txtSsem.TabIndex = 32;
            // 
            // txtSmail
            // 
            txtSmail.Location = new Point(558, 174);
            txtSmail.Name = "txtSmail";
            txtSmail.Size = new Size(172, 27);
            txtSmail.TabIndex = 31;
            // 
            // txtScontact
            // 
            txtScontact.Location = new Point(558, 111);
            txtScontact.Name = "txtScontact";
            txtScontact.Size = new Size(172, 27);
            txtScontact.TabIndex = 30;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Calibri", 10.8F, FontStyle.Bold);
            btnCancel.Location = new Point(521, 239);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(138, 32);
            btnCancel.TabIndex = 29;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Calibri", 10.8F, FontStyle.Bold);
            btnDelete.Location = new Point(350, 239);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(138, 32);
            btnDelete.TabIndex = 28;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Calibri", 10.8F, FontStyle.Bold);
            btnUpdate.Location = new Point(176, 239);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(138, 32);
            btnUpdate.TabIndex = 27;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtDepart
            // 
            txtDepart.Location = new Point(212, 173);
            txtDepart.Name = "txtDepart";
            txtDepart.Size = new Size(172, 27);
            txtDepart.TabIndex = 26;
            // 
            // txtEnroll
            // 
            txtEnroll.Location = new Point(212, 111);
            txtEnroll.Name = "txtEnroll";
            txtEnroll.Size = new Size(172, 27);
            txtEnroll.TabIndex = 25;
            // 
            // txtSname
            // 
            txtSname.Location = new Point(212, 43);
            txtSname.Name = "txtSname";
            txtSname.Size = new Size(172, 27);
            txtSname.TabIndex = 24;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label8.ForeColor = Color.Transparent;
            label8.Location = new Point(400, 177);
            label8.Name = "label8";
            label8.Size = new Size(108, 21);
            label8.TabIndex = 23;
            label8.Text = "Student Email";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label7.ForeColor = Color.Transparent;
            label7.Location = new Point(78, 114);
            label7.Name = "label7";
            label7.Size = new Size(112, 21);
            label7.TabIndex = 22;
            label7.Text = "Enrollment No";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label6.ForeColor = Color.Transparent;
            label6.Location = new Point(78, 176);
            label6.Name = "label6";
            label6.Size = new Size(97, 21);
            label6.TabIndex = 21;
            label6.Text = "Department";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.Transparent;
            label5.Location = new Point(400, 43);
            label5.Name = "label5";
            label5.Size = new Size(138, 21);
            label5.TabIndex = 20;
            label5.Text = "Student Semester";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label9.ForeColor = Color.Transparent;
            label9.Location = new Point(400, 108);
            label9.Name = "label9";
            label9.Size = new Size(124, 21);
            label9.TabIndex = 19;
            label9.Text = "Student Contact";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label10.ForeColor = Color.Transparent;
            label10.Location = new Point(78, 43);
            label10.Name = "label10";
            label10.Size = new Size(112, 21);
            label10.TabIndex = 18;
            label10.Text = "Student Name";
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Calibri", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Transparent;
            button2.Location = new Point(689, 93);
            button2.Name = "button2";
            button2.Size = new Size(82, 27);
            button2.TabIndex = 5;
            button2.Text = "Exit";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btn_refresh
            // 
            btn_refresh.FlatStyle = FlatStyle.Flat;
            btn_refresh.Image = Properties.Resources.icons8_refresh_30;
            btn_refresh.Location = new Point(534, 94);
            btn_refresh.Name = "btn_refresh";
            btn_refresh.Size = new Size(40, 30);
            btn_refresh.TabIndex = 7;
            btn_refresh.UseVisualStyleBackColor = true;
            btn_refresh.Click += btn_refresh_Click;
            // 
            // txtStudentname
            // 
            txtStudentname.Location = new Point(332, 96);
            txtStudentname.Name = "txtStudentname";
            txtStudentname.Size = new Size(194, 27);
            txtStudentname.TabIndex = 6;
            txtStudentname.TextChanged += txtStudentname_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(198, 96);
            label4.Name = "label4";
            label4.Size = new Size(130, 24);
            label4.TabIndex = 4;
            label4.Text = "Name Student";
            label4.Click += label4_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.CornflowerBlue;
            panel3.Controls.Add(label3);
            panel3.ForeColor = Color.Transparent;
            panel3.Location = new Point(12, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(759, 73);
            panel3.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(298, 19);
            label3.Name = "label3";
            label3.Size = new Size(172, 35);
            label3.TabIndex = 0;
            label3.Text = "View Student";
            // 
            // btnAddstudent
            // 
            btnAddstudent.BackColor = Color.LimeGreen;
            btnAddstudent.FlatStyle = FlatStyle.Popup;
            btnAddstudent.Font = new Font("Calibri", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddstudent.ForeColor = Color.Transparent;
            btnAddstudent.Location = new Point(12, 93);
            btnAddstudent.Name = "btnAddstudent";
            btnAddstudent.Size = new Size(114, 27);
            btnAddstudent.TabIndex = 16;
            btnAddstudent.Text = "Add Student";
            btnAddstudent.UseVisualStyleBackColor = false;
            btnAddstudent.Click += btnAddstudent_Click;
            // 
            // ViewStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAddstudent);
            Controls.Add(panel3);
            Controls.Add(button2);
            Controls.Add(panel_student);
            Controls.Add(btn_refresh);
            Controls.Add(data);
            Controls.Add(txtStudentname);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(btnRefresh);
            Controls.Add(txtBookname);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "ViewStudent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ViewStudent";
            Load += ViewStudent_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)data).EndInit();
            panel_student.ResumeLayout(false);
            panel_student.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button btnRefresh;
        private TextBox txtBookname;
        private Label label2;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private DataGridView data;
        private Panel panel_student;
        private Button button2;
        private Button btn_refresh;
        private TextBox txtStudentname;
        private Label label4;
        private Panel panel3;
        private Label label3;
        private TextBox txtSsem;
        private TextBox txtSmail;
        private TextBox txtScontact;
        private Button btnCancel;
        private Button btnDelete;
        private Button btnUpdate;
        private TextBox txtDepart;
        private TextBox txtEnroll;
        private TextBox txtSname;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label9;
        private Label label10;
        private Button btnAddstudent;
    }
}