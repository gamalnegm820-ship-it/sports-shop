namespace SportsShopManagementSystem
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
            close = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            login_Username = new TextBox();
            login_Password = new TextBox();
            label3 = new Label();
            login_ShowPassword = new CheckBox();
            login_btn = new Button();
            label4 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(78, 119, 146);
            panel1.Controls.Add(close);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(338, 38);
            panel1.TabIndex = 0;
            // 
            // close
            // 
            close.BackColor = Color.Maroon;
            close.FlatAppearance.BorderSize = 0;
            close.FlatStyle = FlatStyle.Flat;
            close.ForeColor = Color.White;
            close.Location = new Point(288, 6);
            close.Name = "close";
            close.Size = new Size(38, 29);
            close.TabIndex = 0;
            close.Text = "X";
            close.UseVisualStyleBackColor = false;
            close.Click += close_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(109, 71);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(111, 97);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(109, 171);
            label1.Name = "label1";
            label1.Size = new Size(111, 31);
            label1.TabIndex = 2;
            label1.Text = "Welcome!!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Traditional Arabic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(33, 221);
            label2.Name = "label2";
            label2.Size = new Size(79, 28);
            label2.TabIndex = 3;
            label2.Text = "Username";
            label2.Click += label2_Click;
            // 
            // login_Username
            // 
            login_Username.Location = new Point(33, 253);
            login_Username.Name = "login_Username";
            login_Username.Size = new Size(258, 27);
            login_Username.TabIndex = 4;
            // 
            // login_Password
            // 
            login_Password.Location = new Point(33, 328);
            login_Password.Name = "login_Password";
            login_Password.PasswordChar = '*';
            login_Password.Size = new Size(258, 27);
            login_Password.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Traditional Arabic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(33, 293);
            label3.Name = "label3";
            label3.Size = new Size(76, 28);
            label3.TabIndex = 5;
            label3.Text = "Password";
            // 
            // login_ShowPassword
            // 
            login_ShowPassword.AutoSize = true;
            login_ShowPassword.Font = new Font("Traditional Arabic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_ShowPassword.Location = new Point(33, 371);
            login_ShowPassword.Name = "login_ShowPassword";
            login_ShowPassword.Size = new Size(141, 32);
            login_ShowPassword.TabIndex = 7;
            login_ShowPassword.Text = "Show Password";
            login_ShowPassword.UseVisualStyleBackColor = true;
            login_ShowPassword.CheckedChanged += login_ShowPassword_CheckedChanged;
            // 
            // login_btn
            // 
            login_btn.BackColor = Color.FromArgb(78, 119, 146);
            login_btn.FlatAppearance.BorderSize = 0;
            login_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            login_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            login_btn.FlatStyle = FlatStyle.Flat;
            login_btn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            login_btn.ForeColor = Color.White;
            login_btn.Location = new Point(33, 426);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(258, 40);
            login_btn.TabIndex = 8;
            login_btn.Text = "LOGIN";
            login_btn.UseVisualStyleBackColor = false;
            login_btn.Click += login_btn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Traditional Arabic", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(62, 479);
            label4.Name = "label4";
            label4.Size = new Size(181, 23);
            label4.TabIndex = 9;
            label4.Text = "No account yet ? Regester Here ";
            label4.Click += label4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(338, 543);
            Controls.Add(label4);
            Controls.Add(login_btn);
            Controls.Add(login_ShowPassword);
            Controls.Add(login_Password);
            Controls.Add(label3);
            Controls.Add(login_Username);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button close;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private TextBox login_Username;
        private TextBox login_Password;
        private Label label3;
        private CheckBox login_ShowPassword;
        private Button login_btn;
        private Label label4;
    }
}
