namespace SportsShopManagementSystem
{
    partial class SignupForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignupForm));
            signup_btn = new Button();
            signup_ShowPassword = new CheckBox();
            signup_Password = new TextBox();
            label3 = new Label();
            signup_Username = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            signup_confirmpassword = new TextBox();
            label4 = new Label();
            panel1 = new Panel();
            close = new Button();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // signup_btn
            // 
            signup_btn.BackColor = Color.FromArgb(78, 119, 146);
            signup_btn.FlatAppearance.BorderSize = 0;
            signup_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            signup_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            signup_btn.FlatStyle = FlatStyle.Flat;
            signup_btn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            signup_btn.ForeColor = Color.White;
            signup_btn.Location = new Point(31, 479);
            signup_btn.Name = "signup_btn";
            signup_btn.Size = new Size(258, 40);
            signup_btn.TabIndex = 16;
            signup_btn.Text = "REGISTER";
            signup_btn.UseVisualStyleBackColor = false;
            signup_btn.Click += signup_btn_Click;
            // 
            // signup_ShowPassword
            // 
            signup_ShowPassword.AutoSize = true;
            signup_ShowPassword.Font = new Font("Traditional Arabic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signup_ShowPassword.Location = new Point(34, 430);
            signup_ShowPassword.Name = "signup_ShowPassword";
            signup_ShowPassword.Size = new Size(141, 32);
            signup_ShowPassword.TabIndex = 15;
            signup_ShowPassword.Text = "Show Password";
            signup_ShowPassword.UseVisualStyleBackColor = true;
            signup_ShowPassword.CheckedChanged += signup_ShowPassword_CheckedChanged;
            // 
            // signup_Password
            // 
            signup_Password.Location = new Point(31, 304);
            signup_Password.Name = "signup_Password";
            signup_Password.PasswordChar = '*';
            signup_Password.Size = new Size(258, 27);
            signup_Password.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Traditional Arabic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(31, 273);
            label3.Name = "label3";
            label3.Size = new Size(76, 28);
            label3.TabIndex = 13;
            label3.Text = "Password";
            // 
            // signup_Username
            // 
            signup_Username.Location = new Point(31, 233);
            signup_Username.Name = "signup_Username";
            signup_Username.Size = new Size(258, 27);
            signup_Username.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Traditional Arabic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 201);
            label2.Name = "label2";
            label2.Size = new Size(79, 28);
            label2.TabIndex = 11;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(125, 151);
            label1.Name = "label1";
            label1.Size = new Size(67, 31);
            label1.TabIndex = 10;
            label1.Text = "Hello ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(107, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(111, 97);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // signup_confirmpassword
            // 
            signup_confirmpassword.Location = new Point(34, 386);
            signup_confirmpassword.Name = "signup_confirmpassword";
            signup_confirmpassword.PasswordChar = '*';
            signup_confirmpassword.Size = new Size(258, 27);
            signup_confirmpassword.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Traditional Arabic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(34, 351);
            label4.Name = "label4";
            label4.Size = new Size(138, 28);
            label4.TabIndex = 17;
            label4.Text = "Confirm Password";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(34, 85, 119);
            panel1.Controls.Add(close);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(320, 38);
            panel1.TabIndex = 19;
            // 
            // close
            // 
            close.BackColor = Color.Maroon;
            close.FlatAppearance.BorderSize = 0;
            close.FlatStyle = FlatStyle.Flat;
            close.ForeColor = Color.White;
            close.Location = new Point(270, 3);
            close.Name = "close";
            close.Size = new Size(38, 29);
            close.TabIndex = 0;
            close.Text = "X";
            close.UseVisualStyleBackColor = false;
            close.Click += close_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Traditional Arabic", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(63, 538);
            label5.Name = "label5";
            label5.Size = new Size(204, 23);
            label5.TabIndex = 20;
            label5.Text = "Already have an account? sign in here";
            label5.Click += label5_Click;
            // 
            // SignupForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 611);
            Controls.Add(label5);
            Controls.Add(panel1);
            Controls.Add(signup_confirmpassword);
            Controls.Add(label4);
            Controls.Add(signup_btn);
            Controls.Add(signup_ShowPassword);
            Controls.Add(signup_Password);
            Controls.Add(label3);
            Controls.Add(signup_Username);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SignupForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "SignupForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button signup_btn;
        private CheckBox signup_ShowPassword;
        private TextBox signup_Password;
        private Label label3;
        private TextBox signup_Username;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
        private TextBox signup_confirmpassword;
        private Label label4;
        private Panel panel1;
        private Button close;
        private Label label5;
    }
}