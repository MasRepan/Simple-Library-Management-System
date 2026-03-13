namespace Library
{
    partial class Dashboard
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            contextMenuStrip1 = new ContextMenuStrip(components);
            contextMenuStrip2 = new ContextMenuStrip(components);
            panel2 = new Panel();
            label4 = new Label();
            pictureBox2 = new PictureBox();
            button6 = new Button();
            pnStudent = new Panel();
            label1 = new Label();
            pbStudent = new PictureBox();
            pnLoans = new Panel();
            label2 = new Label();
            pbLoans = new PictureBox();
            pnReturn = new Panel();
            label3 = new Label();
            pbReturn = new PictureBox();
            pnLd = new Panel();
            label5 = new Label();
            pbLd = new PictureBox();
            panel6 = new Panel();
            label6 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbStudent).BeginInit();
            pnLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLoans).BeginInit();
            pnReturn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbReturn).BeginInit();
            pnLd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLd).BeginInit();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.ImageScalingSize = new Size(20, 20);
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(61, 4);
            // 
            // panel2
            // 
            panel2.BackColor = Color.CornflowerBlue;
            panel2.Controls.Add(label4);
            panel2.Controls.Add(pictureBox2);
            panel2.Location = new Point(32, 149);
            panel2.Name = "panel2";
            panel2.Size = new Size(175, 175);
            panel2.TabIndex = 16;
            panel2.Click += panel2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(48, 149);
            label4.Name = "label4";
            label4.Size = new Size(76, 21);
            label4.TabIndex = 0;
            label4.Text = "BOOKS";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(15, 18);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(148, 128);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Red;
            button6.FlatStyle = FlatStyle.Popup;
            button6.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.Transparent;
            button6.Location = new Point(579, 39);
            button6.Name = "button6";
            button6.Size = new Size(60, 30);
            button6.TabIndex = 11;
            button6.Text = "EXIT";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // pnStudent
            // 
            pnStudent.BackColor = Color.CornflowerBlue;
            pnStudent.Controls.Add(label1);
            pnStudent.Controls.Add(pbStudent);
            pnStudent.Location = new Point(240, 149);
            pnStudent.Name = "pnStudent";
            pnStudent.Size = new Size(175, 175);
            pnStudent.TabIndex = 18;
            pnStudent.Click += pnStudent_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(34, 149);
            label1.Name = "label1";
            label1.Size = new Size(107, 21);
            label1.TabIndex = 0;
            label1.Text = "STUDENTS";
            // 
            // pbStudent
            // 
            pbStudent.Image = (Image)resources.GetObject("pbStudent.Image");
            pbStudent.Location = new Point(15, 18);
            pbStudent.Name = "pbStudent";
            pbStudent.Size = new Size(148, 128);
            pbStudent.SizeMode = PictureBoxSizeMode.StretchImage;
            pbStudent.TabIndex = 17;
            pbStudent.TabStop = false;
            pbStudent.Click += pbStudent_Click;
            // 
            // pnLoans
            // 
            pnLoans.BackColor = Color.CornflowerBlue;
            pnLoans.Controls.Add(label2);
            pnLoans.Controls.Add(pbLoans);
            pnLoans.Location = new Point(449, 149);
            pnLoans.Name = "pnLoans";
            pnLoans.Size = new Size(175, 175);
            pnLoans.TabIndex = 18;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(51, 149);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 0;
            label2.Text = "LOANS";
            // 
            // pbLoans
            // 
            pbLoans.Image = (Image)resources.GetObject("pbLoans.Image");
            pbLoans.Location = new Point(15, 18);
            pbLoans.Name = "pbLoans";
            pbLoans.Size = new Size(148, 128);
            pbLoans.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLoans.TabIndex = 17;
            pbLoans.TabStop = false;
            pbLoans.Click += pbLoans_Click;
            // 
            // pnReturn
            // 
            pnReturn.BackColor = Color.CornflowerBlue;
            pnReturn.Controls.Add(label3);
            pnReturn.Controls.Add(pbReturn);
            pnReturn.Location = new Point(129, 370);
            pnReturn.Name = "pnReturn";
            pnReturn.Size = new Size(175, 175);
            pnReturn.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(46, 149);
            label3.Name = "label3";
            label3.Size = new Size(85, 21);
            label3.TabIndex = 0;
            label3.Text = "RETURN";
            // 
            // pbReturn
            // 
            pbReturn.Image = (Image)resources.GetObject("pbReturn.Image");
            pbReturn.Location = new Point(15, 18);
            pbReturn.Name = "pbReturn";
            pbReturn.Size = new Size(148, 128);
            pbReturn.SizeMode = PictureBoxSizeMode.StretchImage;
            pbReturn.TabIndex = 17;
            pbReturn.TabStop = false;
            pbReturn.Click += pbReturn_Click;
            // 
            // pnLd
            // 
            pnLd.BackColor = Color.CornflowerBlue;
            pnLd.Controls.Add(label5);
            pnLd.Controls.Add(pbLd);
            pnLd.Location = new Point(352, 370);
            pnLd.Name = "pnLd";
            pnLd.Size = new Size(175, 175);
            pnLd.TabIndex = 18;
            pnLd.Click += pnLd_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Transparent;
            label5.Location = new Point(26, 149);
            label5.Name = "label5";
            label5.Size = new Size(126, 21);
            label5.TabIndex = 0;
            label5.Text = "LOANS DATA";
            // 
            // pbLd
            // 
            pbLd.Image = (Image)resources.GetObject("pbLd.Image");
            pbLd.Location = new Point(15, 18);
            pbLd.Name = "pbLd";
            pbLd.Size = new Size(148, 128);
            pbLd.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLd.TabIndex = 17;
            pbLd.TabStop = false;
            pbLd.Click += pbLd_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.RoyalBlue;
            panel6.Controls.Add(label6);
            panel6.Controls.Add(button6);
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(667, 114);
            panel6.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Transparent;
            label6.Location = new Point(221, 39);
            label6.Name = "label6";
            label6.Size = new Size(209, 35);
            label6.TabIndex = 0;
            label6.Text = "DASHBOARD";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(664, 614);
            Controls.Add(panel6);
            Controls.Add(pnLd);
            Controls.Add(pnReturn);
            Controls.Add(pnLoans);
            Controls.Add(pnStudent);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "dashboard";
            Load += dashboard_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnStudent.ResumeLayout(false);
            pnStudent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbStudent).EndInit();
            pnLoans.ResumeLayout(false);
            pnLoans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbLoans).EndInit();
            pnReturn.ResumeLayout(false);
            pnReturn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbReturn).EndInit();
            pnLd.ResumeLayout(false);
            pnLd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbLd).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private ContextMenuStrip contextMenuStrip1;
        private ContextMenuStrip contextMenuStrip2;
        private Panel panel2;
        private Label label4;
        private PictureBox pictureBox2;
        private Button button6;
        private Panel pnStudent;
        private Label label1;
        private PictureBox pbStudent;
        private Panel pnLoans;
        private Label label2;
        private PictureBox pbLoans;
        private Panel pnReturn;
        private Label label3;
        private PictureBox pbReturn;
        private Panel pnLd;
        private Label label5;
        private Panel panel6;
        private Label label6;
        private PictureBox pbLd;
    }
}