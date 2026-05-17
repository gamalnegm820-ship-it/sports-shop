namespace SportsShopManagementSystem
{
    partial class cardproduct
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            productname = new Label();
            price = new Label();
            label3 = new Label();
            stock = new Label();
            quantity = new TextBox();
            add_btn = new Button();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(217, 125);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(-3, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(220, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // productname
            // 
            productname.AutoSize = true;
            productname.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            productname.Location = new Point(0, 128);
            productname.Name = "productname";
            productname.Size = new Size(125, 23);
            productname.TabIndex = 1;
            productname.Text = "Product Name";
            // 
            // price
            // 
            price.AutoSize = true;
            price.Location = new Point(3, 151);
            price.Name = "price";
            price.Size = new Size(44, 20);
            price.TabIndex = 2;
            price.Text = "$0.00";
            price.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 171);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 3;
            label3.Text = "Stock";
            // 
            // stock
            // 
            stock.AutoSize = true;
            stock.Location = new Point(54, 171);
            stock.Name = "stock";
            stock.Size = new Size(17, 20);
            stock.TabIndex = 4;
            stock.Text = "0";
            stock.Click += label4_Click;
            // 
            // quantity
            // 
            quantity.Location = new Point(44, 204);
            quantity.Name = "quantity";
            quantity.Size = new Size(81, 27);
            quantity.TabIndex = 5;
            // 
            // add_btn
            // 
            add_btn.BackColor = Color.FromArgb(78, 119, 146);
            add_btn.FlatAppearance.BorderSize = 0;
            add_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            add_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            add_btn.FlatStyle = FlatStyle.Flat;
            add_btn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            add_btn.ForeColor = Color.White;
            add_btn.Location = new Point(131, 206);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(70, 27);
            add_btn.TabIndex = 6;
            add_btn.Text = "ADD";
            add_btn.UseVisualStyleBackColor = false;
            add_btn.Click += add_btn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(3, 211);
            label5.Name = "label5";
            label5.Size = new Size(33, 17);
            label5.TabIndex = 7;
            label5.Text = "QTY";
            // 
            // cardproduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(label5);
            Controls.Add(add_btn);
            Controls.Add(quantity);
            Controls.Add(stock);
            Controls.Add(label3);
            Controls.Add(price);
            Controls.Add(productname);
            Controls.Add(panel1);
            Name = "cardproduct";
            Size = new Size(218, 245);
            Load += cardproduct_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label productname;
        private Label price;
        private Label label3;
        private Label stock;
        private TextBox quantity;
        private Button add_btn;
        private Label label5;
    }
}
