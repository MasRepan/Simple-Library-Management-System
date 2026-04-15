namespace Library
{
    partial class Returnbook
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
            btnSrc = new Button();
            label1 = new Label();
            txtEnroll = new TextBox();
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            dateTimePicker1 = new DateTimePicker();
            btnCancel = new Button();
            btnReturn = new Button();
            txtIssuedate = new TextBox();
            txtBname = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(btnSrc);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtEnroll);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(12, 139);
            panel1.Name = "panel1";
            panel1.Size = new Size(288, 505);
            panel1.TabIndex = 0;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(151, 435);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(93, 33);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click_1;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(43, 435);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(93, 33);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // btnSrc
            // 
            btnSrc.Location = new Point(79, 344);
            btnSrc.Name = "btnSrc";
            btnSrc.Size = new Size(132, 39);
            btnSrc.TabIndex = 2;
            btnSrc.Text = "Search Student";
            btnSrc.UseVisualStyleBackColor = true;
            btnSrc.Click += btnSrc_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(64, 251);
            label1.Name = "label1";
            label1.Size = new Size(163, 22);
            label1.TabIndex = 3;
            label1.Text = "Enter Enrollment No";
            // 
            // txtEnroll
            // 
            txtEnroll.Location = new Point(43, 295);
            txtEnroll.Name = "txtEnroll";
            txtEnroll.Size = new Size(201, 27);
            txtEnroll.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_student_64__2_1;
            pictureBox1.Location = new Point(64, 73);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(159, 152);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(306, 139);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(739, 505);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick_1;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(btnCancel);
            panel2.Controls.Add(btnReturn);
            panel2.Controls.Add(txtIssuedate);
            panel2.Controls.Add(txtBname);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(12, 650);
            panel2.Name = "panel2";
            panel2.Size = new Size(1035, 218);
            panel2.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(342, 140);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(371, 27);
            dateTimePicker1.TabIndex = 14;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.FlatStyle = FlatStyle.Popup;
            btnCancel.Font = new Font("Calibri", 12F, FontStyle.Bold);
            btnCancel.ForeColor = Color.Transparent;
            btnCancel.Location = new Point(819, 115);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(130, 41);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.LimeGreen;
            btnReturn.FlatStyle = FlatStyle.Popup;
            btnReturn.Font = new Font("Calibri", 12F, FontStyle.Bold);
            btnReturn.ForeColor = Color.Transparent;
            btnReturn.Location = new Point(819, 52);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(130, 41);
            btnReturn.TabIndex = 12;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click_1;
            // 
            // txtIssuedate
            // 
            txtIssuedate.Location = new Point(342, 91);
            txtIssuedate.Name = "txtIssuedate";
            txtIssuedate.Size = new Size(371, 27);
            txtIssuedate.TabIndex = 10;
            // 
            // txtBname
            // 
            txtBname.Location = new Point(342, 39);
            txtBname.Name = "txtBname";
            txtBname.Size = new Size(371, 27);
            txtBname.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(149, 140);
            label4.Name = "label4";
            label4.Size = new Size(181, 28);
            label4.TabIndex = 8;
            label4.Text = "Book Return Date";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(149, 90);
            label3.Name = "label3";
            label3.Size = new Size(164, 28);
            label3.TabIndex = 7;
            label3.Text = "Book Issue Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(149, 39);
            label2.Name = "label2";
            label2.Size = new Size(122, 28);
            label2.TabIndex = 6;
            label2.Text = "Book Name";
            // 
            // panel3
            // 
            panel3.BackColor = Color.CornflowerBlue;
            panel3.Controls.Add(label5);
            panel3.Location = new Point(12, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(1033, 102);
            panel3.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Calibri", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Transparent;
            label5.Location = new Point(464, 36);
            label5.Name = "label5";
            label5.Size = new Size(171, 35);
            label5.TabIndex = 3;
            label5.Text = "Return Books";
            // 
            // Returnbook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1071, 529);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "Returnbook";
            Text = "Returnbook";
            Load += Returnbook_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox txtEnroll;
        private PictureBox pictureBox1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Button btnExit;
        private Button btnRefresh;
        private Button btnSrc;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnCancel;
        private Button btnReturn;
        private TextBox txtIssuedate;
        private TextBox txtBname;
        private DateTimePicker dateTimePicker1;
        private Panel panel3;
        private Label label5;
    }
}