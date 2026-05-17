namespace SportsShopManagementSystem
{
    partial class InventoryForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            label9 = new Label();
            panel2 = new Panel();
            inventory_CLEARbtn = new Button();
            inventory_DELETEbtn = new Button();
            inventory_UPDATEbtn = new Button();
            inventory_ADDbtn = new Button();
            inventory_importbtn = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            inventory_status = new ComboBox();
            label4 = new Label();
            inventory_price = new TextBox();
            label5 = new Label();
            inventory_stock = new TextBox();
            label6 = new Label();
            inventory_category = new ComboBox();
            label3 = new Label();
            inventory_produtname = new TextBox();
            label2 = new Label();
            inventory_produtID = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label9);
            panel1.Location = new Point(12, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(1061, 379);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(78, 52, 46);
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(31, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1001, 319);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Traditional Arabic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(31, 12);
            label9.Name = "label9";
            label9.Size = new Size(110, 27);
            label9.TabIndex = 3;
            label9.Text = "All Products";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(inventory_CLEARbtn);
            panel2.Controls.Add(inventory_DELETEbtn);
            panel2.Controls.Add(inventory_UPDATEbtn);
            panel2.Controls.Add(inventory_ADDbtn);
            panel2.Controls.Add(inventory_importbtn);
            panel2.Controls.Add(flowLayoutPanel1);
            panel2.Controls.Add(inventory_status);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(inventory_price);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(inventory_stock);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(inventory_category);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(inventory_produtname);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(inventory_produtID);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(12, 417);
            panel2.Name = "panel2";
            panel2.Size = new Size(1061, 284);
            panel2.TabIndex = 1;
            // 
            // inventory_CLEARbtn
            // 
            inventory_CLEARbtn.BackColor = Color.FromArgb(78, 119, 146);
            inventory_CLEARbtn.FlatAppearance.BorderSize = 0;
            inventory_CLEARbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            inventory_CLEARbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            inventory_CLEARbtn.FlatStyle = FlatStyle.Flat;
            inventory_CLEARbtn.ForeColor = Color.White;
            inventory_CLEARbtn.Location = new Point(688, 230);
            inventory_CLEARbtn.Name = "inventory_CLEARbtn";
            inventory_CLEARbtn.Size = new Size(153, 29);
            inventory_CLEARbtn.TabIndex = 17;
            inventory_CLEARbtn.Text = "CLEAR";
            inventory_CLEARbtn.UseVisualStyleBackColor = false;
            inventory_CLEARbtn.Click += inventory_CLEARbtn_Click;
            // 
            // inventory_DELETEbtn
            // 
            inventory_DELETEbtn.BackColor = Color.FromArgb(78, 119, 146);
            inventory_DELETEbtn.FlatAppearance.BorderSize = 0;
            inventory_DELETEbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            inventory_DELETEbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            inventory_DELETEbtn.FlatStyle = FlatStyle.Flat;
            inventory_DELETEbtn.ForeColor = Color.White;
            inventory_DELETEbtn.Location = new Point(494, 230);
            inventory_DELETEbtn.Name = "inventory_DELETEbtn";
            inventory_DELETEbtn.Size = new Size(153, 29);
            inventory_DELETEbtn.TabIndex = 16;
            inventory_DELETEbtn.Text = "DELETE";
            inventory_DELETEbtn.UseVisualStyleBackColor = false;
            inventory_DELETEbtn.Click += inventory_DELETEbtn_Click;
            // 
            // inventory_UPDATEbtn
            // 
            inventory_UPDATEbtn.BackColor = Color.FromArgb(78, 119, 146);
            inventory_UPDATEbtn.FlatAppearance.BorderSize = 0;
            inventory_UPDATEbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            inventory_UPDATEbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            inventory_UPDATEbtn.FlatStyle = FlatStyle.Flat;
            inventory_UPDATEbtn.ForeColor = Color.White;
            inventory_UPDATEbtn.Location = new Point(262, 230);
            inventory_UPDATEbtn.Name = "inventory_UPDATEbtn";
            inventory_UPDATEbtn.Size = new Size(153, 29);
            inventory_UPDATEbtn.TabIndex = 15;
            inventory_UPDATEbtn.Text = "UPDATE";
            inventory_UPDATEbtn.UseVisualStyleBackColor = false;
            inventory_UPDATEbtn.Click += inventory_UPDATEbtn_Click;
            // 
            // inventory_ADDbtn
            // 
            inventory_ADDbtn.BackColor = Color.FromArgb(78, 119, 146);
            inventory_ADDbtn.FlatAppearance.BorderSize = 0;
            inventory_ADDbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            inventory_ADDbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            inventory_ADDbtn.FlatStyle = FlatStyle.Flat;
            inventory_ADDbtn.ForeColor = Color.White;
            inventory_ADDbtn.Location = new Point(56, 230);
            inventory_ADDbtn.Name = "inventory_ADDbtn";
            inventory_ADDbtn.Size = new Size(153, 29);
            inventory_ADDbtn.TabIndex = 14;
            inventory_ADDbtn.Text = "ADD";
            inventory_ADDbtn.UseVisualStyleBackColor = false;
            inventory_ADDbtn.Click += inventory_ADDbtn_Click;
            // 
            // inventory_importbtn
            // 
            inventory_importbtn.BackColor = Color.FromArgb(78, 119, 146);
            inventory_importbtn.FlatAppearance.BorderSize = 0;
            inventory_importbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            inventory_importbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            inventory_importbtn.FlatStyle = FlatStyle.Flat;
            inventory_importbtn.ForeColor = Color.White;
            inventory_importbtn.Location = new Point(889, 181);
            inventory_importbtn.Name = "inventory_importbtn";
            inventory_importbtn.Size = new Size(153, 29);
            inventory_importbtn.TabIndex = 13;
            inventory_importbtn.Text = "IMPORT";
            inventory_importbtn.UseVisualStyleBackColor = false;
            inventory_importbtn.Click += inventory_importbtn_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Location = new Point(889, 29);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(153, 146);
            flowLayoutPanel1.TabIndex = 12;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 143);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // inventory_status
            // 
            inventory_status.FormattingEnabled = true;
            inventory_status.Items.AddRange(new object[] { "Available", "UnAvailble" });
            inventory_status.Location = new Point(550, 147);
            inventory_status.Name = "inventory_status";
            inventory_status.Size = new Size(230, 28);
            inventory_status.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(463, 155);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 10;
            label4.Text = "Status";
            // 
            // inventory_price
            // 
            inventory_price.Location = new Point(550, 95);
            inventory_price.Name = "inventory_price";
            inventory_price.Size = new Size(230, 27);
            inventory_price.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(463, 95);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 8;
            label5.Text = "Price";
            // 
            // inventory_stock
            // 
            inventory_stock.Location = new Point(550, 42);
            inventory_stock.Name = "inventory_stock";
            inventory_stock.Size = new Size(230, 27);
            inventory_stock.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(459, 42);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 6;
            label6.Text = "Stock";
            // 
            // inventory_category
            // 
            inventory_category.FormattingEnabled = true;
            inventory_category.Location = new Point(147, 150);
            inventory_category.Name = "inventory_category";
            inventory_category.Size = new Size(230, 28);
            inventory_category.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(66, 158);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 4;
            label3.Text = "Category";
            // 
            // inventory_produtname
            // 
            inventory_produtname.Location = new Point(147, 98);
            inventory_produtname.Name = "inventory_produtname";
            inventory_produtname.Size = new Size(230, 27);
            inventory_produtname.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 98);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 2;
            label2.Text = "Product Name";
            // 
            // inventory_produtID
            // 
            inventory_produtID.Location = new Point(147, 45);
            inventory_produtID.Name = "inventory_produtID";
            inventory_produtID.Size = new Size(230, 27);
            inventory_produtID.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 45);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 0;
            label1.Text = "Product ID";
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "InventoryForm";
            Size = new Size(1091, 721);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label9;
        private TextBox inventory_produtID;
        private Label label1;
        private ComboBox inventory_status;
        private Label label4;
        private TextBox inventory_price;
        private Label label5;
        private TextBox inventory_stock;
        private Label label6;
        private ComboBox inventory_category;
        private Label label3;
        private TextBox inventory_produtname;
        private Label label2;
        private Button inventory_importbtn;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox pictureBox1;
        private Button inventory_CLEARbtn;
        private Button inventory_DELETEbtn;
        private Button inventory_UPDATEbtn;
        private Button inventory_ADDbtn;
        private DataGridView dataGridView1;
    }
}
