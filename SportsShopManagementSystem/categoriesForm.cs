using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SportsShopManagementSystem
{

    public partial class categoriesForm : UserControl
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dell\Documents\SportsshopSystem.mdf;Integrated Security=True;Connect Timeout=30 ";
        public categoriesForm()
        {
            InitializeComponent();
            displaycategories();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (categories_category.Text == "" || categories_status.SelectedIndex == -1)
            {
                MessageBox.Show("Empty Failds", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SqlConnection connect = new SqlConnection(connection))
                {
                    connect.Open();
                    string selectCategory = "SELECT * FROM categorIES WHERE category=@cat ";
                    using (SqlCommand checkCat = new SqlCommand(selectCategory, connect))
                    {
                        checkCat.Parameters.AddWithValue("@cat", categories_category.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(checkCat);
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        if (table.Rows.Count > 0)
                        {
                            MessageBox.Show(categories_category.Text.Trim() + "is existing already", "Erorr Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string insertData = "INSERT INTO categories(category,status,date_insert)VALUES(@cat,@status,@date)";
                            using (SqlCommand cmd = new SqlCommand(insertData, connect))
                            {
                                cmd.Parameters.AddWithValue("@cat", categories_category.Text.Trim());
                                cmd.Parameters.AddWithValue("@status", categories_status.SelectedItem.ToString());

                                DateTime today = DateTime.Now;
                                cmd.Parameters.AddWithValue("@date", today);
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Added Successfully", "Information Message ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                clearFailds();

                            }
                        }
                    }
                }

            }
            displaycategories();

        }
        void clearFailds()
        {
            categories_category.Clear();
            categories_status.SelectedIndex = -1;
            getID = 0;

        }

        private void categories_clearbtn_Click(object sender, EventArgs e)
        {
            clearFailds();
        }
        public void displaycategories()
        {
            categorieslist cData = new categorieslist();
            List<categorieslist> listData = cData.categoriesListData();

            dataGridView1.DataSource = listData;
        }

        private int getID = 0;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                getID = (int)row.Cells[0].Value;
                categories_category.Text = row.Cells[1].Value.ToString();
                categories_status.Text = row.Cells[2].Value.ToString();
            }
        }

        private void categories_updatebtn_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                MessageBox.Show("Select item first ", "Error Mesaage", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                if (MessageBox.Show($"Are you sure you want to update this ID:{getID}?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string updateData = "UPDATE categories SET category = @cat,status=@status WHERE id=@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            cmd.Parameters.AddWithValue("@cat", categories_category.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", categories_status.SelectedItem.ToString());
                            cmd.ExecuteNonQuery();
                            clearFailds();

                            MessageBox.Show("Update successfuly", "Information Mesaage", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                        connect.Close();
                    }






                }
            }
            displaycategories();
        }

        private void categories_deletebtn_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                MessageBox.Show("Select item first ", "Error Mesaage", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                if (MessageBox.Show($"Are you sure you want to delete this ID:{getID}?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string updateData = "DELETE FROM categories WHERE id =@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                           
                            cmd.ExecuteNonQuery();
                            clearFailds();

                            MessageBox.Show("delete successfuly", "Information Mesaage", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                        connect.Close();
                    }






                }
            }
            displaycategories();

        }
    }
}
