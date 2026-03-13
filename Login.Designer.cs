namespace Library
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            username_input = new TextBox();
            password_input = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            label3 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // username_input
            // 
            username_input.BorderStyle = BorderStyle.FixedSingle;
            username_input.Cursor = Cursors.Hand;
            username_input.Location = new Point(62, 176);
            username_input.Margin = new Padding(100);
            username_input.Name = "username_input";
            username_input.Size = new Size(296, 27);
            username_input.TabIndex = 4;
            username_input.TextChanged += textBox4_TextChanged;
            // 
            // password_input
            // 
            password_input.BorderStyle = BorderStyle.FixedSingle;
            password_input.Location = new Point(62, 278);
            password_input.Name = "password_input";
            password_input.Size = new Size(296, 27);
            password_input.TabIndex = 5;
            password_input.TextChanged += textBox5_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Transparent;
            button1.Location = new Point(62, 357);
            button1.Name = "button1";
            button1.Size = new Size(296, 51);
            button1.TabIndex = 6;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial", 12F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(161, 137);
            label1.Name = "label1";
            label1.Size = new Size(105, 24);
            label1.TabIndex = 7;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Arial", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(161, 242);
            label2.Name = "label2";
            label2.Size = new Size(103, 24);
            label2.TabIndex = 8;
            label2.Text = "Password";
            // 
            // panel1
            // 
            panel1.BackColor = Color.CornflowerBlue;
            panel1.Controls.Add(label3);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(426, 73);
            panel1.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(161, 21);
            label3.Name = "label3";
            label3.Size = new Size(103, 33);
            label3.TabIndex = 0;
            label3.Text = "LOGIN";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(427, 460);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(password_input);
            Controls.Add(username_input);
            ForeColor = Color.DimGray;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox username_input;
        private TextBox password_input;
        private Button button1;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private Label label3;
        private Label label4;
    }
}
