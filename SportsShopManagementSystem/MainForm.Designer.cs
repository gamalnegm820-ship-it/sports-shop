namespace SportsShopManagementSystem
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panel1 = new Panel();
            label2 = new Label();
            close = new Button();
            panel2 = new Panel();
            panel4 = new Panel();
            logout_btn = new Button();
            customers_btn = new Button();
            categories_btn = new Button();
            inventory_btn = new Button();
            shop_btn = new Button();
            dashboard_btn = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            flowLayoutPanel1 = new FlowLayoutPanel();
            categoriesForm1 = new categoriesForm();
            dashboardForm1 = new dashboardForm();
            shopForm1 = new ShopForm();
            inventoryForm3 = new InventoryForm();
            customersForm1 = new CustomersForm();
            inventoryForm1 = new InventoryForm();
            inventoryForm2 = new InventoryForm();
            customersForm2 = new CustomersForm();
            customersForm3 = new CustomersForm();
            inventoryForm4 = new InventoryForm();
            customersForm4 = new CustomersForm();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(34, 85, 119);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(close);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1367, 38);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(46, 2);
            label2.Name = "label2";
            label2.Size = new Size(312, 31);
            label2.TabIndex = 1;
            label2.Text = "Sports Shop Management System";
            // 
            // close
            // 
            close.BackColor = Color.Maroon;
            close.FlatAppearance.BorderSize = 0;
            close.FlatStyle = FlatStyle.Flat;
            close.ForeColor = Color.White;
            close.Location = new Point(1311, 3);
            close.Name = "close";
            close.Size = new Size(44, 29);
            close.TabIndex = 0;
            close.Text = "X";
            close.UseVisualStyleBackColor = false;
            close.Click += close_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(34, 85, 119);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(logout_btn);
            panel2.Controls.Add(customers_btn);
            panel2.Controls.Add(categories_btn);
            panel2.Controls.Add(inventory_btn);
            panel2.Controls.Add(shop_btn);
            panel2.Controls.Add(dashboard_btn);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 38);
            panel2.Name = "panel2";
            panel2.Size = new Size(276, 724);
            panel2.TabIndex = 2;
            panel2.Paint += panel2_Paint;
            // 
            // panel4
            // 
            panel4.Location = new Point(276, 6);
            panel4.Name = "panel4";
            panel4.Size = new Size(1088, 718);
            panel4.TabIndex = 0;
            // 
            // logout_btn
            // 
            logout_btn.BackColor = Color.FromArgb(78, 119, 146);
            logout_btn.FlatAppearance.BorderSize = 0;
            logout_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            logout_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            logout_btn.FlatStyle = FlatStyle.Flat;
            logout_btn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logout_btn.ForeColor = Color.White;
            logout_btn.Location = new Point(12, 670);
            logout_btn.Name = "logout_btn";
            logout_btn.Size = new Size(244, 42);
            logout_btn.TabIndex = 5;
            logout_btn.Text = "Logout";
            logout_btn.UseVisualStyleBackColor = false;
            logout_btn.Click += logout_btn_Click;
            // 
            // customers_btn
            // 
            customers_btn.BackColor = Color.FromArgb(78, 119, 146);
            customers_btn.FlatAppearance.BorderSize = 0;
            customers_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            customers_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            customers_btn.FlatStyle = FlatStyle.Flat;
            customers_btn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            customers_btn.ForeColor = Color.White;
            customers_btn.Location = new Point(12, 518);
            customers_btn.Name = "customers_btn";
            customers_btn.Size = new Size(244, 42);
            customers_btn.TabIndex = 4;
            customers_btn.Text = "Customers";
            customers_btn.UseVisualStyleBackColor = false;
            customers_btn.Click += customers_btn_Click;
            // 
            // categories_btn
            // 
            categories_btn.BackColor = Color.FromArgb(78, 119, 146);
            categories_btn.FlatAppearance.BorderSize = 0;
            categories_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            categories_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            categories_btn.FlatStyle = FlatStyle.Flat;
            categories_btn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            categories_btn.ForeColor = Color.White;
            categories_btn.Location = new Point(12, 268);
            categories_btn.Name = "categories_btn";
            categories_btn.Size = new Size(244, 42);
            categories_btn.TabIndex = 3;
            categories_btn.Text = "Categories";
            categories_btn.UseVisualStyleBackColor = false;
            categories_btn.Click += categories_btn_Click;
            // 
            // inventory_btn
            // 
            inventory_btn.BackColor = Color.FromArgb(78, 119, 146);
            inventory_btn.FlatAppearance.BorderSize = 0;
            inventory_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            inventory_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            inventory_btn.FlatStyle = FlatStyle.Flat;
            inventory_btn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inventory_btn.ForeColor = Color.White;
            inventory_btn.Location = new Point(12, 395);
            inventory_btn.Name = "inventory_btn";
            inventory_btn.Size = new Size(244, 42);
            inventory_btn.TabIndex = 3;
            inventory_btn.Text = "Inventory";
            inventory_btn.UseVisualStyleBackColor = false;
            inventory_btn.Click += inventory_btn_Click;
            // 
            // shop_btn
            // 
            shop_btn.BackColor = Color.FromArgb(78, 119, 146);
            shop_btn.FlatAppearance.BorderSize = 0;
            shop_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            shop_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            shop_btn.FlatStyle = FlatStyle.Flat;
            shop_btn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            shop_btn.ForeColor = Color.White;
            shop_btn.Location = new Point(12, 332);
            shop_btn.Name = "shop_btn";
            shop_btn.Size = new Size(244, 42);
            shop_btn.TabIndex = 3;
            shop_btn.Text = "Shop";
            shop_btn.UseVisualStyleBackColor = false;
            shop_btn.Click += shop_btn_Click;
            // 
            // dashboard_btn
            // 
            dashboard_btn.BackColor = Color.FromArgb(78, 119, 146);
            dashboard_btn.FlatAppearance.BorderSize = 0;
            dashboard_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            dashboard_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            dashboard_btn.FlatStyle = FlatStyle.Flat;
            dashboard_btn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dashboard_btn.ForeColor = Color.White;
            dashboard_btn.Location = new Point(12, 455);
            dashboard_btn.Name = "dashboard_btn";
            dashboard_btn.Size = new Size(244, 42);
            dashboard_btn.TabIndex = 2;
            dashboard_btn.Text = "DashBoard";
            dashboard_btn.UseVisualStyleBackColor = false;
            dashboard_btn.Click += dashboard_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(46, 186);
            label1.Name = "label1";
            label1.Size = new Size(166, 31);
            label1.TabIndex = 1;
            label1.Text = "Welcome Admin";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(34, 41);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(197, 131);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(categoriesForm1);
            flowLayoutPanel1.Controls.Add(dashboardForm1);
            flowLayoutPanel1.Controls.Add(shopForm1);
            flowLayoutPanel1.Controls.Add(inventoryForm3);
            flowLayoutPanel1.Controls.Add(customersForm1);
            flowLayoutPanel1.Controls.Add(inventoryForm1);
            flowLayoutPanel1.Controls.Add(inventoryForm2);
            flowLayoutPanel1.Controls.Add(customersForm2);
            flowLayoutPanel1.Controls.Add(customersForm3);
            flowLayoutPanel1.Controls.Add(inventoryForm4);
            flowLayoutPanel1.Controls.Add(customersForm4);
            flowLayoutPanel1.Location = new Point(276, 41);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1091, 721);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // categoriesForm1
            // 
            categoriesForm1.Location = new Point(3, 3);
            categoriesForm1.Name = "categoriesForm1";
            categoriesForm1.Size = new Size(1364, 904);
            categoriesForm1.TabIndex = 6;
            // 
            // dashboardForm1
            // 
            dashboardForm1.Location = new Point(3, 913);
            dashboardForm1.Name = "dashboardForm1";
            dashboardForm1.Size = new Size(1364, 901);
            dashboardForm1.TabIndex = 5;
            // 
            // shopForm1
            // 
            shopForm1.Location = new Point(3, 1820);
            shopForm1.Name = "shopForm1";
            shopForm1.Size = new Size(1364, 901);
            shopForm1.TabIndex = 4;
            // 
            // inventoryForm3
            // 
            inventoryForm3.Location = new Point(3, 2727);
            inventoryForm3.Name = "inventoryForm3";
            inventoryForm3.Size = new Size(1364, 901);
            inventoryForm3.TabIndex = 3;
            // 
            // customersForm1
            // 
            customersForm1.Location = new Point(3, 3634);
            customersForm1.Name = "customersForm1";
            customersForm1.Size = new Size(1364, 901);
            customersForm1.TabIndex = 0;
            customersForm1.Load += customersForm1_Load_1;
            // 
            // inventoryForm1
            // 
            inventoryForm1.Location = new Point(3, 4541);
            inventoryForm1.Name = "inventoryForm1";
            inventoryForm1.Size = new Size(1364, 901);
            inventoryForm1.TabIndex = 1;
            // 
            // inventoryForm2
            // 
            inventoryForm2.Location = new Point(3, 5448);
            inventoryForm2.Name = "inventoryForm2";
            inventoryForm2.Size = new Size(1364, 901);
            inventoryForm2.TabIndex = 2;
            // 
            // customersForm2
            // 
            customersForm2.Location = new Point(3, 6355);
            customersForm2.Name = "customersForm2";
            customersForm2.Size = new Size(1364, 901);
            customersForm2.TabIndex = 7;
            // 
            // customersForm3
            // 
            customersForm3.Location = new Point(3, 7262);
            customersForm3.Name = "customersForm3";
            customersForm3.Size = new Size(1364, 901);
            customersForm3.TabIndex = 8;
            // 
            // inventoryForm4
            // 
            inventoryForm4.Location = new Point(3, 8169);
            inventoryForm4.Name = "inventoryForm4";
            inventoryForm4.Size = new Size(1364, 901);
            inventoryForm4.TabIndex = 9;
            // 
            // customersForm4
            // 
            customersForm4.Location = new Point(3, 9076);
            customersForm4.Name = "customersForm4";
            customersForm4.Size = new Size(1364, 901);
            customersForm4.TabIndex = 10;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1367, 762);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button close;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Button dashboard_btn;
        private Label label1;
        private Label label2;
        private Button logout_btn;
        private Button customers_btn;
        private Button categories_btn;
        private Button inventory_btn;
        private Button shop_btn;
        private Panel panel4;
        private ContextMenuStrip contextMenuStrip1;
        private FlowLayoutPanel flowLayoutPanel1;
        private CustomersForm customersForm1;
        private dashboardForm dashboardForm1;
        private ShopForm shopForm1;
        private InventoryForm inventoryForm3;
        private InventoryForm inventoryForm1;
        private InventoryForm inventoryForm2;
        private categoriesForm categoriesForm1;
        private CustomersForm customersForm2;
        private CustomersForm customersForm3;
        private InventoryForm inventoryForm4;
        private CustomersForm customersForm4;
    }
}