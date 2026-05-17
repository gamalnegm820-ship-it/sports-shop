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
    public partial class InventoryForm : UserControl
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dell\Documents\SportsshopSystem.mdf;Integrated Security=True;Connect Timeout=30 ";
        public InventoryForm()
        {
            InitializeComponent();
            displayCategories();
            displayproducts();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void displayproducts()
        {
            productsList cData = new productsList();
            List<productsList> listData = cData.productListData();
            dataGridView1.DataSource = listData;

        }
        public void displayCategories()
        {
            inventory_category.Items.Clear();
            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                string selectCat = "SELECT* FROM categories WHERE status ='Available'";
                using (SqlCommand cmd = new SqlCommand(selectCat, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        inventory_category.Items.Add(reader["category"]);
                    }
                }

            }
        }


        private void inventory_ADDbtn_Click(object sender, EventArgs e)
        {
            if (inventory_produtID.Text == "" || inventory_produtname.Text == "" || inventory_category.SelectedIndex == -1 || inventory_stock.Text == "" || inventory_price.Text == "" || inventory_status.Text == "" || pictureBox1.Image == null)
            {
                MessageBox.Show("Empty Failds", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SqlConnection connect = new SqlConnection(connection))
                {
                    connect.Open();
                    string checkproductid = "SELECT*FROM products WHERE productid=@prodid";
                    using (SqlCommand checkprodid = new SqlCommand(checkproductid, connect))
                    {
                        checkprodid.Parameters.AddWithValue("@prodid", inventory_produtID.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(checkprodid);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count != 0)
                        {
                            MessageBox.Show($"{inventory_produtID.Text.Trim()} is existing already ", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

                            string insertData = "INSERT INTO products(productid,productname,category,stock,price,status,image,date_insert)VALUES(@productid,@productname,@category,@stock,@price,@status,@image,@date)";

                            string relativePath = Path.Combine("produucts_directory", inventory_produtID.Text.Trim() + ".jpg");
                            string path = Path.Combine(baseDirectory, relativePath);
                            string directorypath = Path.GetDirectoryName(path);
                            if (!Directory.Exists(directorypath))
                            {
                                Directory.CreateDirectory(directorypath);
                            }
                            File.Copy(pictureBox1.ImageLocation, path, true);

                            using (SqlCommand cmd = new SqlCommand(insertData, connect))
                            {
                                cmd.Parameters.AddWithValue("@productid", inventory_produtID.Text.Trim());
                                cmd.Parameters.AddWithValue("@productname", inventory_produtname.Text.Trim());
                                cmd.Parameters.AddWithValue("@category", inventory_category.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@stock", inventory_stock.Text.Trim());
                                cmd.Parameters.AddWithValue("@price", inventory_price.Text.Trim());
                                cmd.Parameters.AddWithValue("@status", inventory_status.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@image", path);


                                DateTime today = DateTime.Now;
                                cmd.Parameters.AddWithValue("@date", today);
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Added Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                clearFields();
                            }

                        }
                    }

                }
            }
            displayproducts();


        }

        private void inventory_importbtn_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "All Image Files |*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";
                string imagePath = "";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = dialog.FileName;
                    pictureBox1.ImageLocation = imagePath;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erorr:{ex}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void clearFields()
        {
            inventory_produtID.Clear();
            inventory_produtname.Clear();
            inventory_category.SelectedIndex = -1;
            inventory_price.Clear();
            inventory_stock.Clear();
            inventory_status.SelectedIndex = -1;
            pictureBox1.Image = null;
            getID = 0;
        }
        private void inventory_CLEARbtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private int getID = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                getID = (int)row.Cells[0].Value;
                inventory_produtID.Text = row.Cells[1].Value.ToString();
                inventory_produtname.Text = row.Cells[2].Value.ToString();
                inventory_category.Text = row.Cells[3].Value.ToString();
                inventory_stock.Text = row.Cells[4].Value.ToString();
                inventory_price.Text = row.Cells[5].Value.ToString();
                inventory_status.Text = row.Cells[6].Value.ToString();

                string imagePath = row.Cells[7].Value.ToString();
                try
                {
                    if (imagePath != null)
                    {
                        pictureBox1.Image = Image.FromFile(imagePath);
                    }
                    else
                    {
                        pictureBox1.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error:{ex}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void inventory_UPDATEbtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Are you sure you want to update id{getID}", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (getID == 0)
                {
                    MessageBox.Show("Empty Failds", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string checkproductid = "SELECT * FROM products WHERE productid =@prodid ";
                        using (SqlCommand checkprod = new SqlCommand(checkproductid, connect))
                        {
                            checkprod.Parameters.AddWithValue("@prodid", inventory_produtID.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(checkprod);
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count >= 2)
                            {
                                MessageBox.Show(inventory_produtID.Text.Trim() + "Was Existing already", "Error Message ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string updateData = "UPDATE products SET productid = @prodid,productname=@prodname,category=@cat,stock=@stock,price=@price,status=@status,date_update=@date WHERE id=@id";
                                using (SqlCommand cmd = new SqlCommand(updateData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@prodid", inventory_produtID.Text.Trim());
                                    cmd.Parameters.AddWithValue("@prodname", inventory_produtname.Text.Trim());
                                    cmd.Parameters.AddWithValue("@cat", inventory_category.Text.Trim());
                                    cmd.Parameters.AddWithValue("@stock", inventory_stock.Text.Trim());
                                    cmd.Parameters.AddWithValue("@price", inventory_price.Text.Trim());
                                    cmd.Parameters.AddWithValue("@status", inventory_status.SelectedItem.ToString());
                                    DateTime today = DateTime.Now;
                                    cmd.Parameters.AddWithValue("@date", today);
                                    cmd.Parameters.AddWithValue("@id", getID);
                                    cmd.ExecuteNonQuery();
                                    MessageBox.Show("Updated Successfully", "Information Message ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    clearFields();
                                }
                            }
                        }
                    }
                }
            }


            displayproducts();
        }

        private void inventory_DELETEbtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Are you sure you want to delete id{getID}", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (getID == 0)
                {
                    MessageBox.Show("Empty Failds", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string updateData = "DELETE FROM products WHERE id=@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Deleted Successfully", "Information Message ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clearFields();
                        }  
                        
                    }
                }
            }


            displayproducts();
        }
    }
}
