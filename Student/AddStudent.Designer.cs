namespace Library
{
    partial class AddStudent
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddStudent));
            btnCancel = new Button();
            btnSave = new Button();
            txtEmail = new TextBox();
            txtContact = new TextBox();
            txtDepartement = new TextBox();
            txtEnroll = new TextBox();
            txtStudentname = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtStudentsmt = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.OrangeRed;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Transparent;
            btnCancel.Location = new Point(573, 401);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(109, 34);
            btnCancel.TabIndex = 28;
            btnCancel.Text = "Exit";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.LimeGreen;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.Transparent;
            btnSave.Location = new Point(428, 401);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(109, 34);
            btnSave.TabIndex = 27;
            btnSave.Text = "Save Info";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(508, 340);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(252, 27);
            txtEmail.TabIndex = 25;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(508, 297);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(252, 27);
            txtContact.TabIndex = 24;
            // 
            // txtDepartement
            // 
            txtDepartement.Location = new Point(508, 218);
            txtDepartement.Name = "txtDepartement";
            txtDepartement.Size = new Size(252, 27);
            txtDepartement.TabIndex = 23;
            // 
            // txtEnroll
            // 
            txtEnroll.Location = new Point(508, 178);
            txtEnroll.Name = "txtEnroll";
            txtEnroll.Size = new Size(252, 27);
            txtEnroll.TabIndex = 22;
            // 
            // txtStudentname
            // 
            txtStudentname.Location = new Point(508, 135);
            txtStudentname.Name = "txtStudentname";
            txtStudentname.Size = new Size(252, 27);
            txtStudentname.TabIndex = 21;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 10.8F);
            label7.Location = new Point(348, 345);
            label7.Name = "label7";
            label7.Size = new Size(110, 22);
            label7.TabIndex = 20;
            label7.Text = "Student Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 10.8F);
            label6.Location = new Point(348, 302);
            label6.Name = "label6";
            label6.Size = new Size(128, 22);
            label6.TabIndex = 19;
            label6.Text = "Student Contact";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 10.8F);
            label5.Location = new Point(348, 257);
            label5.Name = "label5";
            label5.Size = new Size(138, 22);
            label5.TabIndex = 18;
            label5.Text = "Student Semester";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 10.8F);
            label4.Location = new Point(348, 219);
            label4.Name = "label4";
            label4.Size = new Size(107, 22);
            label4.TabIndex = 17;
            label4.Text = "Departement";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 10.8F);
            label3.Location = new Point(348, 176);
            label3.Name = "label3";
            label3.Size = new Size(116, 22);
            label3.TabIndex = 16;
            label3.Text = "Enrollment No";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 10.8F);
            label2.Location = new Point(348, 132);
            label2.Name = "label2";
            label2.Size = new Size(114, 22);
            label2.TabIndex = 15;
            label2.Text = "Student Name";
            // 
            // txtStudentsmt
            // 
            txtStudentsmt.Location = new Point(508, 257);
            txtStudentsmt.Name = "txtStudentsmt";
            txtStudentsmt.Size = new Size(252, 27);
            txtStudentsmt.TabIndex = 29;
            // 
            // panel1
            // 
            panel1.BackColor = Color.CornflowerBlue;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(804, 105);
            panel1.TabIndex = 30;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(273, 33);
            label1.Name = "label1";
            label1.Size = new Size(291, 38);
            label1.TabIndex = 1;
            label1.Text = "ADD STUDENT PAGE";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(35, 105);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(266, 315);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 31;
            pictureBox1.TabStop = false;
            // 
            // AddStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(txtStudentsmt);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtEmail);
            Controls.Add(txtContact);
            Controls.Add(txtDepartement);
            Controls.Add(txtEnroll);
            Controls.Add(txtStudentname);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Name = "AddStudent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddStudent";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnSave;
        private TextBox txtEmail;
        private TextBox txtContact;
        private TextBox txtDepartement;
        private TextBox txtEnroll;
        private TextBox txtStudentname;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtStudentsmt;
        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
    }
}