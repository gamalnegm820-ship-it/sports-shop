namespace SportsShopManagementSystem
{
    partial class ShopForm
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShopForm));
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            prodName = new DataGridViewTextBoxColumn();
            QTY = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            shop_receiptbtn = new Button();
            shop_placeorderbtn = new Button();
            shop_amount = new Label();
            label5 = new Label();
            shop_change = new TextBox();
            label3 = new Label();
            shop_total = new Label();
            label1 = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Location = new Point(24, 24);
            panel1.Name = "panel1";
            panel1.Size = new Size(650, 675);
            panel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Location = new Point(14, 12);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(617, 647);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(shop_receiptbtn);
            panel2.Controls.Add(shop_placeorderbtn);
            panel2.Controls.Add(shop_amount);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(shop_change);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(shop_total);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(694, 24);
            panel2.Name = "panel2";
            panel2.Size = new Size(379, 675);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(78, 119, 146);
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, prodName, QTY, price });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = SystemColors.Control;
            dataGridView1.Location = new Point(17, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(78, 119, 146);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(343, 319);
            dataGridView1.TabIndex = 9;
            // 
            // id
            // 
            id.HeaderText = "id";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.ReadOnly = true;
            // 
            // prodName
            // 
            prodName.HeaderText = "prodName";
            prodName.MinimumWidth = 6;
            prodName.Name = "prodName";
            prodName.ReadOnly = true;
            // 
            // QTY
            // 
            QTY.HeaderText = "QTY";
            QTY.MinimumWidth = 6;
            QTY.Name = "QTY";
            QTY.ReadOnly = true;
            // 
            // price
            // 
            price.HeaderText = "price";
            price.MinimumWidth = 6;
            price.Name = "price";
            price.ReadOnly = true;
            // 
            // shop_receiptbtn
            // 
            shop_receiptbtn.BackColor = Color.FromArgb(78, 119, 146);
            shop_receiptbtn.FlatAppearance.BorderSize = 0;
            shop_receiptbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            shop_receiptbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            shop_receiptbtn.FlatStyle = FlatStyle.Flat;
            shop_receiptbtn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            shop_receiptbtn.ForeColor = Color.White;
            shop_receiptbtn.Location = new Point(22, 596);
            shop_receiptbtn.Name = "shop_receiptbtn";
            shop_receiptbtn.Size = new Size(338, 50);
            shop_receiptbtn.TabIndex = 8;
            shop_receiptbtn.Text = "RECEIPT";
            shop_receiptbtn.UseVisualStyleBackColor = false;
            shop_receiptbtn.Click += shop_receiptbtn_Click;
            // 
            // shop_placeorderbtn
            // 
            shop_placeorderbtn.BackColor = Color.FromArgb(78, 119, 146);
            shop_placeorderbtn.FlatAppearance.BorderSize = 0;
            shop_placeorderbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            shop_placeorderbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            shop_placeorderbtn.FlatStyle = FlatStyle.Flat;
            shop_placeorderbtn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            shop_placeorderbtn.ForeColor = Color.White;
            shop_placeorderbtn.Location = new Point(22, 513);
            shop_placeorderbtn.Name = "shop_placeorderbtn";
            shop_placeorderbtn.Size = new Size(338, 51);
            shop_placeorderbtn.TabIndex = 7;
            shop_placeorderbtn.Text = "Place Order";
            shop_placeorderbtn.UseVisualStyleBackColor = false;
            shop_placeorderbtn.Click += shop_placeorderbtn_Click;
            // 
            // shop_amount
            // 
            shop_amount.AutoSize = true;
            shop_amount.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            shop_amount.Location = new Point(209, 460);
            shop_amount.Name = "shop_amount";
            shop_amount.Size = new Size(50, 31);
            shop_amount.TabIndex = 6;
            shop_amount.Text = "0.00";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold);
            label5.Location = new Point(106, 460);
            label5.Name = "label5";
            label5.Size = new Size(88, 31);
            label5.TabIndex = 5;
            label5.Text = "Amount";
            // 
            // shop_change
            // 
            shop_change.Location = new Point(209, 405);
            shop_change.Name = "shop_change";
            shop_change.Size = new Size(138, 27);
            shop_change.TabIndex = 4;
            shop_change.Enter += shop_change_Enter;
            shop_change.KeyDown += shop_change_KeyDown;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold);
            label3.Location = new Point(106, 403);
            label3.Name = "label3";
            label3.Size = new Size(82, 31);
            label3.TabIndex = 3;
            label3.Text = "Change";
            // 
            // shop_total
            // 
            shop_total.AutoSize = true;
            shop_total.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            shop_total.Location = new Point(209, 372);
            shop_total.Name = "shop_total";
            shop_total.Size = new Size(50, 31);
            shop_total.TabIndex = 2;
            shop_total.Text = "0.00";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold);
            label1.Location = new Point(106, 366);
            label1.Name = "label1";
            label1.Size = new Size(84, 31);
            label1.TabIndex = 1;
            label1.Text = "Total($)";
            // 
            // printDocument1
            // 
            printDocument1.BeginPrint += printDocument1_BeginPrint;
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // ShopForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ShopForm";
            Size = new Size(1091, 721);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private TextBox shop_change;
        private Label label3;
        private Label shop_total;
        private Label label1;
        private Label shop_amount;
        private Label label5;
        private Button shop_placeorderbtn;
        private Button shop_receiptbtn;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn prodName;
        private DataGridViewTextBoxColumn QTY;
        private DataGridViewTextBoxColumn price;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}
