using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace SportsShopManagementSystem
{
    public partial class ShopForm : UserControl
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dell\Documents\SportsshopSystem.mdf;Integrated Security=True;Connect Timeout=30 ";
        public ShopForm()
        {
            InitializeComponent();
            LoadProducts();
        }
        public void carditems(int id, string productname, string stock, string price, Image image, string prductid, string category, string quantity)
        {
            var card = new cardproduct()
            {
                id = id,
                ProductName = productname,
                Productstock = stock,
                Productprice = price,
                ProductImage = image,
                ProductId = prductid,
                Category = category,
                productQuantity = quantity
            };
            flowLayoutPanel1.Controls.Add(card);
            card.selectCard += (q, w) =>
            {
                var selectedCard = (cardproduct)q;
                bool flag = false;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["id"].Value != null && (int)row.Cells["id"].Value == selectedCard.id)
                    {
                        decimal getPrice = Convert.ToDecimal(selectedCard.Productprice.Replace("$", ""));
                        int getQuantity = Convert.ToInt32(selectedCard.productQuantity);
                        row.Cells["price"].Value = getPrice * getQuantity;
                        row.Cells["QTY"].Value = selectedCard.productQuantity;
                        flag = true;
                        break;
                    }

                }
                if (!flag)
                {
                    decimal getPrice = Convert.ToDecimal(selectedCard.Productprice.Replace("$", ""));
                    int getQuantity = Convert.ToInt32(selectedCard.productQuantity);
                    dataGridView1.Rows.Add(selectedCard.id, selectedCard.ProductName, getQuantity, getPrice * getQuantity);
                }
                updateTotalprice();
            };


        }
        private void updateTotalprice()
        {
            decimal totalPrice = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["id"].Value != null)
                {
                    decimal price = Convert.ToDecimal(row.Cells["price"].Value);
                    totalPrice += price;
                }
            }
            shop_total.Text = $"${totalPrice:F2}";
        }
        public void LoadProducts()
        {
            try
            {
                using (SqlConnection connect = new SqlConnection(connection))
                {
                    connect.Open();
                    string selectData = "SELECT * FROM products ";
                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        flowLayoutPanel1.Controls.Clear();
                        foreach (DataRow row in table.Rows)
                        {
                            int id = row["id"] != DBNull.Value ? (int)row["id"] : 0;
                            string productname = row["productname"] != DBNull.Value ? row["productname"].ToString() : "N/A";
                            string stock = row["productname"] != DBNull.Value ? row["stock"].ToString() : "0";
                            string price = row["productname"] != DBNull.Value ? $"${row["price"].ToString()}.00" : "0.00";

                            string productid = row["productid"] != DBNull.Value ? row["productid"].ToString() : "N/A";
                            string category = row["category"] != DBNull.Value ? row["category"].ToString() : "N/A";

                            Image image = null;
                            if (row["image"] != DBNull.Value)
                            {
                                string imagePath = row["image"].ToString();
                                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                                {
                                    try
                                    {
                                        image = Image.FromFile(imagePath);
                                    }
                                    catch (Exception ex)
                                    {
                                        image = null;
                                    }

                                }
                            }


                            carditems(id, productname, stock, price, image, productid, category, "");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex}", "Error Message ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void shop_change_Enter(object sender, EventArgs e)
        {


        }
        bool check = false;

        private void shop_change_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    decimal getTotalPrice = Convert.ToDecimal(shop_total.Text.Replace("$", ""));
                    decimal getChange = Convert.ToDecimal(shop_change.Text);
                    if (getTotalPrice > getChange)
                    {
                        MessageBox.Show("Invalid: Insufficient Amount", "Error Message ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        check = true;
                        shop_amount.Text = $"${(getChange - getTotalPrice):0.00}";
                    }
                    e.SuppressKeyPress = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex}", "Error Message ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }

        }

        private void shop_placeorderbtn_Click(object sender, EventArgs e)
        {
            if (!check)
            {
                MessageBox.Show("Invalid: Insufficient Amount", "Error Message ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                if (MessageBox.Show("Are you sure you want to place the order?", "Confirm Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();

                        string countData = "SELECT COUNT(*) FROM orders";
                        int count = 1;
                        using (SqlCommand cData = new SqlCommand(countData, connect))
                        {
                            count = Convert.ToInt32(cData.ExecuteScalar()) + 1;
                        }
                        List<string> productIds = new List<string>();
                        List<string> quantities = new List<string>();
                        List<string> prices = new List<string>();

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (row.Cells["id"].Value != null && row.Cells["QTY"] != null && row.Cells["price"] != null)
                            {
                                productIds.Add(row.Cells["id"].Value.ToString());
                                quantities.Add(row.Cells["QTY"].Value.ToString());
                                prices.Add(row.Cells["price"].Value.ToString());
                            }
                        }
                        string productIdsString = string.Join(",", productIds);
                        string quantitiesString = string.Join(",", quantities);
                        string pricesString = string.Join(",", prices);

                        decimal totalAmount = Convert.ToDecimal(shop_total.Text.Replace("$", ""));

                        string insrtData = "INSERT INTO orders(customerId,productids,quantities,prices,total,date_order )VALUES(@id,@pid,@qty,@price,@total,@date)";
                        using (SqlCommand cmd = new SqlCommand(insrtData, connect))
                        {
                            cmd.Parameters.AddWithValue("@id", $"(CID-{count}");
                            cmd.Parameters.AddWithValue("@pid", productIdsString);
                            cmd.Parameters.AddWithValue("@qty", quantitiesString);
                            cmd.Parameters.AddWithValue("@price", pricesString);
                            cmd.Parameters.AddWithValue("@total", totalAmount);


                            DateTime today = DateTime.Now;
                            cmd.Parameters.AddWithValue("@date", today);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                for (int q = 0; q < productIds.Count; q++)
                                {
                                    string getStockData = "SELECT stock FROM products WHERE id=@id";
                                    int currentstock = 0;
                                    using (SqlCommand getSD = new SqlCommand(getStockData, connect))
                                    {
                                        getSD.Parameters.AddWithValue("@id", productIds[q]);
                                        object result = getSD.ExecuteScalar();
                                        if (result != null)
                                        {
                                            currentstock = Convert.ToInt32(result);

                                        }
                                    }
                                    int newstock = currentstock - Convert.ToInt32(quantities[q]);
                                    if (newstock < 0)
                                    {
                                        MessageBox.Show($"Insufficient stock for product ID:{productIds[q]} ", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    string updateData = "UPDATE products SET stock = stock - @qty WHERE id = @id";
                                    using (SqlCommand uCmd = new SqlCommand(updateData, connect))
                                    {
                                        uCmd.Parameters.AddWithValue("@qty", newstock);
                                        uCmd.Parameters.AddWithValue("@id", productIds[q]);
                                        uCmd.ExecuteNonQuery();
                                    }

                                }
                                MessageBox.Show("Order placed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Order placement  Faild!", "fail", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }
                        }
                    }
                }
            }
        }
        private int rowIndex = 0;
        private void shop_receiptbtn_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(printDocument1_BeginPrint);

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rowIndex = 0;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
         
       
            float y = 0;
            int count = 0;
            int colWidth = 120;
            int headerMargin = 10;
            int tableMargin = 20;

            // تعريف الخطوط
            Font font = new Font("Arial", 12);
            Font bold = new Font("Arial", 12, FontStyle.Bold);
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font labelFont = new Font("Arial", 14, FontStyle.Bold);

            float margin = e.MarginBounds.Top;

            // تنسيق محاذاة النص (توسيط)
            StringFormat alignCenter = new StringFormat();
            alignCenter.Alignment = StringAlignment.Center;
            alignCenter.LineAlignment = StringAlignment.Center;

            // تعريف نص رأس الصفحة ورسمه
            string headerText = "RECEIPT ";
            y = (margin + count * headerFont.GetHeight(e.Graphics) + headerMargin);
            e.Graphics.DrawString(headerText, headerFont, Brushes.Black, e.MarginBounds.Left + (dataGridView1.Columns.Count / 2) * colWidth, y, alignCenter);

            count++;
            y += tableMargin;

            // تعريف عناوين أعمدة الجدول
            string[] header = { "PID", "Category", "Qty", "Price" };

            // حلقة لرسم عناوين الأعمدة
            for (int q = 0; q < header.Length; q++)
            {
                y = margin + count * bold.GetHeight(e.Graphics) + tableMargin;
                e.Graphics.DrawString(header[q], bold, Brushes.Black, e.MarginBounds.Left + q * colWidth, y, alignCenter);
            }
            count++;

            // حساب المساحة المتبقية والبدء في طباعة الصفوف
            float rSpace = e.MarginBounds.Bottom - y;

            while (rowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[rowIndex];

                for (int q = 0; q < dataGridView1.Columns.Count; q++)
                {
                    object cellValue = row.Cells[q].Value;
                    string cell = (cellValue != null) ? cellValue.ToString() : string.Empty;

                    y = margin + count * font.GetHeight(e.Graphics) + tableMargin;
                    e.Graphics.DrawString(cell, font, Brushes.Black, e.MarginBounds.Left + q * colWidth, y, alignCenter);
                }
                count++;
                rowIndex++;

                // التحقق من وجود مساحة كافية في الصفحة الحالية
                if (y + font.GetHeight(e.Graphics) > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                // حساب هوامش التذييل (Footer)
                int labelMargin = (int)Math.Min(rSpace, 200);

                DateTime today = DateTime.Now;

                // حساب موقع بدء طباعة النصوص في أسفل الفاتورة
                float labelX = e.MarginBounds.Right - e.Graphics.MeasureString("----------------------------", labelFont).Width;

                y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);

                // طباعة إجمالي السعر، المبلغ المدفوع، والمتبقي (Change)
                e.Graphics.DrawString($"Total Price: \t${shop_total.Text.Trim()}\nAmount: \t${shop_change.Text.Trim()}\n\t\t--------\nChange: \t{shop_amount.Text.Trim()}", labelFont, Brushes.Black, labelX, y);

                // تعديل الهامش لطباعة التاريخ
                labelMargin = (int)Math.Min(rSpace, -40);

                string labelText = today.ToString();

                y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);

                // طباعة تاريخ اليوم في نهاية الفاتورة
                e.Graphics.DrawString(labelText, labelFont, Brushes.Black, e.MarginBounds.Right - e.Graphics.MeasureString("----------------------------", labelFont).Width, y);
            }


        }



    }
    
}

