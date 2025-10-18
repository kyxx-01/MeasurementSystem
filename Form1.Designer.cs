namespace MeasurementSystem
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            logo = new PictureBox();
            panel2 = new Panel();
            forgetpswrdbtn = new Button();
            loginbtn = new Button();
            pswrdpnl = new Panel();
            pswrdbx = new TextBox();
            pictureBox2 = new PictureBox();
            userpnl = new Panel();
            userbx = new TextBox();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            closebtn = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            panel2.SuspendLayout();
            pswrdpnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            userpnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(41, 128, 185);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(logo);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(323, 530);
            panel1.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(249, 448);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 5;
            label5.Text = "Group 1";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(217, 433);
            label4.Name = "label4";
            label4.Size = new Size(82, 15);
            label4.TabIndex = 4;
            label4.Text = "Developed by";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(217, 280);
            label3.Name = "label3";
            label3.Size = new Size(83, 25);
            label3.TabIndex = 3;
            label3.Text = "System";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 241);
            label2.Name = "label2";
            label2.Size = new Size(297, 25);
            label2.TabIndex = 2;
            label2.Text = "Measurement Management";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(129, 205);
            label1.Name = "label1";
            label1.Size = new Size(171, 25);
            label1.TabIndex = 1;
            label1.Text = "Welcome to the";
            // 
            // logo
            // 
            logo.Image = (Image)resources.GetObject("logo.Image");
            logo.Location = new Point(95, 40);
            logo.Name = "logo";
            logo.Size = new Size(120, 120);
            logo.SizeMode = PictureBoxSizeMode.StretchImage;
            logo.TabIndex = 0;
            logo.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(forgetpswrdbtn);
            panel2.Controls.Add(loginbtn);
            panel2.Controls.Add(pswrdpnl);
            panel2.Controls.Add(userpnl);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(closebtn);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(323, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(427, 530);
            panel2.TabIndex = 1;
            // 
            // forgetpswrdbtn
            // 
            forgetpswrdbtn.BackColor = SystemColors.Control;
            forgetpswrdbtn.FlatAppearance.BorderSize = 0;
            forgetpswrdbtn.FlatStyle = FlatStyle.Flat;
            forgetpswrdbtn.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            forgetpswrdbtn.ForeColor = Color.FromArgb(41, 128, 185);
            forgetpswrdbtn.Location = new Point(152, 396);
            forgetpswrdbtn.Name = "forgetpswrdbtn";
            forgetpswrdbtn.Size = new Size(120, 25);
            forgetpswrdbtn.TabIndex = 8;
            forgetpswrdbtn.Text = "Forget Password?";
            forgetpswrdbtn.UseVisualStyleBackColor = false;
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.FromArgb(41, 128, 185);
            loginbtn.FlatAppearance.BorderSize = 0;
            loginbtn.FlatStyle = FlatStyle.Flat;
            loginbtn.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbtn.ForeColor = Color.Black;
            loginbtn.Location = new Point(135, 335);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(148, 35);
            loginbtn.TabIndex = 7;
            loginbtn.Text = "LOG IN";
            loginbtn.UseVisualStyleBackColor = false;
            // 
            // pswrdpnl
            // 
            pswrdpnl.BackColor = SystemColors.Control;
            pswrdpnl.Controls.Add(pswrdbx);
            pswrdpnl.Controls.Add(pictureBox2);
            pswrdpnl.Location = new Point(0, 236);
            pswrdpnl.Name = "pswrdpnl";
            pswrdpnl.Size = new Size(427, 45);
            pswrdpnl.TabIndex = 1;
            // 
            // pswrdbx
            // 
            pswrdbx.BackColor = SystemColors.Control;
            pswrdbx.BorderStyle = BorderStyle.None;
            pswrdbx.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pswrdbx.Location = new Point(53, 12);
            pswrdbx.Name = "pswrdbx";
            pswrdbx.Size = new Size(359, 20);
            pswrdbx.TabIndex = 8;
            pswrdbx.UseSystemPasswordChar = true;
            pswrdbx.Click += pswrdbx_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(15, 11);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(24, 24);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // userpnl
            // 
            userpnl.BackColor = SystemColors.Control;
            userpnl.Controls.Add(userbx);
            userpnl.Controls.Add(pictureBox1);
            userpnl.Location = new Point(0, 185);
            userpnl.Name = "userpnl";
            userpnl.Size = new Size(427, 45);
            userpnl.TabIndex = 0;
            // 
            // userbx
            // 
            userbx.BackColor = Color.White;
            userbx.BorderStyle = BorderStyle.None;
            userbx.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userbx.Location = new Point(53, 13);
            userbx.Name = "userbx";
            userbx.Size = new Size(359, 20);
            userbx.TabIndex = 9;
            userbx.Click += userbx_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(24, 24);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(46, 135);
            label6.Name = "label6";
            label6.Size = new Size(226, 25);
            label6.TabIndex = 6;
            label6.Text = "Log into you account";
            // 
            // closebtn
            // 
            closebtn.Cursor = Cursors.Hand;
            closebtn.FlatAppearance.BorderSize = 0;
            closebtn.FlatStyle = FlatStyle.Flat;
            closebtn.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            closebtn.ForeColor = Color.FromArgb(41, 128, 185);
            closebtn.Location = new Point(387, 0);
            closebtn.Name = "closebtn";
            closebtn.Size = new Size(40, 40);
            closebtn.TabIndex = 0;
            closebtn.Text = "X";
            closebtn.UseVisualStyleBackColor = true;
            closebtn.Click += closebtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(750, 530);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pswrdpnl.ResumeLayout(false);
            pswrdpnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            userpnl.ResumeLayout(false);
            userpnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox logo;
        private Panel panel2;
        private Label label1;
        private Label label3;
        private Label label2;
        private Label label5;
        private Label label4;
        private Button closebtn;
        private Label label6;
        private Panel userpnl;
        private Panel pswrdpnl;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button loginbtn;
        private TextBox pswrdbx;
        private Button forgetpswrdbtn;
        private TextBox userbx;
    }
}
