namespace Library
{
    partial class ViewBook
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            txtBookname = new TextBox();
            btnRefresh = new Button();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            txtPDate = new TextBox();
            txtQuantity = new TextBox();
            txtPrice = new TextBox();
            btnCancel = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            txtPublication = new TextBox();
            txtAuthor = new TextBox();
            txtName = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            button1 = new Button();
            btnAdd = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.CornflowerBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(801, 95);
            panel1.TabIndex = 0;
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
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(223, 103);
            label2.Name = "label2";
            label2.Size = new Size(107, 24);
            label2.TabIndex = 1;
            label2.Text = "Name Book";
            // 
            // txtBookname
            // 
            txtBookname.Location = new Point(336, 103);
            txtBookname.Name = "txtBookname";
            txtBookname.Size = new Size(194, 27);
            txtBookname.TabIndex = 2;
            txtBookname.TextChanged += txtBookname_TextChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Image = Properties.Resources.icons8_refresh_30;
            btnRefresh.Location = new Point(536, 101);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(40, 30);
            btnRefresh.TabIndex = 3;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(8, 137);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(763, 317);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gray;
            panel2.Controls.Add(txtPDate);
            panel2.Controls.Add(txtQuantity);
            panel2.Controls.Add(txtPrice);
            panel2.Controls.Add(btnCancel);
            panel2.Controls.Add(btnDelete);
            panel2.Controls.Add(btnUpdate);
            panel2.Controls.Add(txtPublication);
            panel2.Controls.Add(txtAuthor);
            panel2.Controls.Add(txtName);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(8, 460);
            panel2.Name = "panel2";
            panel2.Size = new Size(763, 313);
            panel2.TabIndex = 5;
            // 
            // txtPDate
            // 
            txtPDate.Location = new Point(524, 54);
            txtPDate.Name = "txtPDate";
            txtPDate.Size = new Size(172, 27);
            txtPDate.TabIndex = 17;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(524, 185);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(172, 27);
            txtQuantity.TabIndex = 16;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(524, 122);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(172, 27);
            txtPrice.TabIndex = 15;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Calibri", 10.8F, FontStyle.Bold);
            btnCancel.Location = new Point(487, 250);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(138, 32);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Calibri", 10.8F, FontStyle.Bold);
            btnDelete.Location = new Point(316, 250);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(138, 32);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Calibri", 10.8F, FontStyle.Bold);
            btnUpdate.Location = new Point(142, 250);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(138, 32);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtPublication
            // 
            txtPublication.Location = new Point(178, 184);
            txtPublication.Name = "txtPublication";
            txtPublication.Size = new Size(172, 27);
            txtPublication.TabIndex = 8;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(178, 122);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(172, 27);
            txtAuthor.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(178, 54);
            txtName.Name = "txtName";
            txtName.Size = new Size(172, 27);
            txtName.TabIndex = 6;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label8.ForeColor = Color.Transparent;
            label8.Location = new Point(366, 188);
            label8.Name = "label8";
            label8.Size = new Size(112, 21);
            label8.TabIndex = 5;
            label8.Text = "Book Quantity";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label7.ForeColor = Color.Transparent;
            label7.Location = new Point(44, 125);
            label7.Name = "label7";
            label7.Size = new Size(99, 21);
            label7.TabIndex = 4;
            label7.Text = "Book Author";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label6.ForeColor = Color.Transparent;
            label6.Location = new Point(44, 187);
            label6.Name = "label6";
            label6.Size = new Size(128, 21);
            label6.TabIndex = 3;
            label6.Text = "Book Publication";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.Transparent;
            label5.Location = new Point(366, 54);
            label5.Name = "label5";
            label5.Size = new Size(152, 21);
            label5.TabIndex = 2;
            label5.Text = "Book Purchase Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(366, 119);
            label4.Name = "label4";
            label4.Size = new Size(85, 21);
            label4.TabIndex = 1;
            label4.Text = "Book Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(44, 54);
            label3.Name = "label3";
            label3.Size = new Size(92, 21);
            label3.TabIndex = 0;
            label3.Text = "Book Name";
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Calibri", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Transparent;
            button1.Location = new Point(689, 100);
            button1.Name = "button1";
            button1.Size = new Size(82, 27);
            button1.TabIndex = 2;
            button1.Text = "Exit";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LimeGreen;
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Font = new Font("Calibri", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.Transparent;
            btnAdd.Location = new Point(8, 104);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 27);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add Book";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // ViewBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(800, 509);
            Controls.Add(btnAdd);
            Controls.Add(button1);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(btnRefresh);
            Controls.Add(txtBookname);
            Controls.Add(label2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ViewBook";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ViewBook";
            Load += ViewBook_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox textBox1;
        private Button btnRefresh;
        private DataGridView dataGridView1;
        private Panel panel2;
        private TextBox txtQuantity;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button button4;
        private Button button3;
        private Button button2;
        private DateTimePicker dateTimePicker1;
        private TextBox txtPublication;
        private TextBox txtAuthor;
        private TextBox txtName;
        private TextBox textBox6;
        private TextBox txtPrice;
        private TextBox txtPDate;
        private Button btnCancel;
        private Button btnDelete;
        private Button btnUpdate;
        private TextBox txtBookname;
        private Button button1;
        private Button btnAdd;
    }
}