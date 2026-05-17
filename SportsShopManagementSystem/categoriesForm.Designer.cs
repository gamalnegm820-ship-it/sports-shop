namespace SportsShopManagementSystem
{
    partial class categoriesForm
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
            categories_deletebtn = new Button();
            categories_clearbtn = new Button();
            categories_updatebtn = new Button();
            categories_addbtn = new Button();
            categories_status = new ComboBox();
            label2 = new Label();
            categories_category = new TextBox();
            label1 = new Label();
            label9 = new Label();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(categories_deletebtn);
            panel1.Controls.Add(categories_clearbtn);
            panel1.Controls.Add(categories_updatebtn);
            panel1.Controls.Add(categories_addbtn);
            panel1.Controls.Add(categories_status);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(categories_category);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(24, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(336, 682);
            panel1.TabIndex = 0;
            // 
            // categories_deletebtn
            // 
            categories_deletebtn.BackColor = Color.FromArgb(78, 119, 146);
            categories_deletebtn.FlatAppearance.BorderSize = 0;
            categories_deletebtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            categories_deletebtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            categories_deletebtn.FlatStyle = FlatStyle.Flat;
            categories_deletebtn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            categories_deletebtn.ForeColor = Color.White;
            categories_deletebtn.Location = new Point(182, 253);
            categories_deletebtn.Name = "categories_deletebtn";
            categories_deletebtn.Size = new Size(116, 55);
            categories_deletebtn.TabIndex = 12;
            categories_deletebtn.Text = "Delete";
            categories_deletebtn.UseVisualStyleBackColor = false;
            categories_deletebtn.Click += categories_deletebtn_Click;
            // 
            // categories_clearbtn
            // 
            categories_clearbtn.BackColor = Color.FromArgb(78, 119, 146);
            categories_clearbtn.FlatAppearance.BorderSize = 0;
            categories_clearbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            categories_clearbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            categories_clearbtn.FlatStyle = FlatStyle.Flat;
            categories_clearbtn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            categories_clearbtn.ForeColor = Color.White;
            categories_clearbtn.Location = new Point(16, 253);
            categories_clearbtn.Name = "categories_clearbtn";
            categories_clearbtn.Size = new Size(116, 55);
            categories_clearbtn.TabIndex = 11;
            categories_clearbtn.Text = "Clear";
            categories_clearbtn.UseVisualStyleBackColor = false;
            categories_clearbtn.Click += categories_clearbtn_Click;
            // 
            // categories_updatebtn
            // 
            categories_updatebtn.BackColor = Color.FromArgb(78, 119, 146);
            categories_updatebtn.FlatAppearance.BorderSize = 0;
            categories_updatebtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            categories_updatebtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            categories_updatebtn.FlatStyle = FlatStyle.Flat;
            categories_updatebtn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            categories_updatebtn.ForeColor = Color.White;
            categories_updatebtn.Location = new Point(182, 165);
            categories_updatebtn.Name = "categories_updatebtn";
            categories_updatebtn.Size = new Size(116, 55);
            categories_updatebtn.TabIndex = 10;
            categories_updatebtn.Text = "Update";
            categories_updatebtn.UseVisualStyleBackColor = false;
            categories_updatebtn.Click += categories_updatebtn_Click;
            // 
            // categories_addbtn
            // 
            categories_addbtn.BackColor = Color.FromArgb(78, 119, 146);
            categories_addbtn.FlatAppearance.BorderSize = 0;
            categories_addbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(122, 153, 173);
            categories_addbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 153, 173);
            categories_addbtn.FlatStyle = FlatStyle.Flat;
            categories_addbtn.Font = new Font("Traditional Arabic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            categories_addbtn.ForeColor = Color.White;
            categories_addbtn.Location = new Point(16, 165);
            categories_addbtn.Name = "categories_addbtn";
            categories_addbtn.Size = new Size(116, 55);
            categories_addbtn.TabIndex = 9;
            categories_addbtn.Text = "ADD";
            categories_addbtn.UseVisualStyleBackColor = false;
            categories_addbtn.Click += button1_Click;
            // 
            // categories_status
            // 
            categories_status.FormattingEnabled = true;
            categories_status.Items.AddRange(new object[] { "Available", "Not Available" });
            categories_status.Location = new Point(16, 108);
            categories_status.Name = "categories_status";
            categories_status.Size = new Size(300, 28);
            categories_status.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Traditional Arabic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(16, 78);
            label2.Name = "label2";
            label2.Size = new Size(60, 27);
            label2.TabIndex = 7;
            label2.Text = "Status";
            // 
            // categories_category
            // 
            categories_category.Location = new Point(16, 39);
            categories_category.Multiline = true;
            categories_category.Name = "categories_category";
            categories_category.Size = new Size(300, 27);
            categories_category.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Traditional Arabic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(16, 9);
            label1.Name = "label1";
            label1.Size = new Size(85, 27);
            label1.TabIndex = 5;
            label1.Text = "Category";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Traditional Arabic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(13, 9);
            label9.Name = "label9";
            label9.Size = new Size(124, 27);
            label9.TabIndex = 4;
            label9.Text = "All Categories";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label9);
            panel2.Location = new Point(377, 21);
            panel2.Name = "panel2";
            panel2.Size = new Size(692, 682);
            panel2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
            dataGridView1.Location = new Point(13, 39);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(666, 626);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // categoriesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "categoriesForm";
            Size = new Size(1091, 721);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label9;
        private Panel panel2;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private TextBox categories_category;
        private Button categories_addbtn;
        private ComboBox categories_status;
        private Button categories_deletebtn;
        private Button categories_clearbtn;
        private Button categories_updatebtn;
    }
}
