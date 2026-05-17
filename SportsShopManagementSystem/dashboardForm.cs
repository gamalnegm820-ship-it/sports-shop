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
    public partial class dashboardForm : UserControl
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dell\Documents\SportsshopSystem.mdf;Integrated Security=True;Connect Timeout=30 ";
        public dashboardForm()
        {
            InitializeComponent();
            displaytotalusers();
            displaytotalproducts();
            displaytodayrevenus();
            displaytotalrevenue();
            displayTodaysSales();
        }
        public void displayTodaysSales()
        {
            customerslist cData = new customerslist();
            List<customerslist> listData = cData.todaysSalescustomerlistData();
            dataGridView1.DataSource = listData;

        }
        public void displaytotalusers()
        {
            using(SqlConnection connect =new SqlConnection(connection))
            {
                connect.Open();
                string selectData = "SELECT COUNT(id) FROM users";
                using (SqlCommand cmd = new SqlCommand(selectData,connect))
                {
                    SqlDataReader reader= cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int count = Convert.ToInt32(reader[0]);
                        dashboard_totalproducts.Text = count.ToString();

                    }

                }
            }
        }
        public void displaytotalproducts()
        {
            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                string selectData = "SELECT COUNT(id) FROM products";
                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int count = Convert.ToInt32(reader[0]);
                        dashboard_totalusers.Text = count.ToString();

                    }

                }
            }
        }
        public void displaytodayrevenus()
        {
            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                string selectData = "SELECT SUM(CAST(total as DECIMAL(10,2))) FROM orders WHERE date_order =@date";
                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    DateTime today = DateTime.Now;
                    string getToday=today.ToString("yyyy-MM-dd");
                    cmd.Parameters.AddWithValue("@date", getToday);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        if (reader[0] != DBNull.Value)
                        {
                            decimal revenue = Convert.ToDecimal(reader[0]);
                            dashboard_todaylrevenue.Text = "$" + revenue.ToString("0.00");

                        }
                        else
                        {
                            dashboard_todaylrevenue.Text = "$0.00";
                        }
                        

                    }

                }
            }
        }
        public void displaytotalrevenue()
        {
            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                string selectData = "SELECT SUM(CAST(total as DECIMAL(10,2))) FROM orders ";
                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    
                    
                    
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        if (reader[0] != DBNull.Value)
                        {
                            decimal revenue = Convert.ToDecimal(reader[0]);
                            dashboard_totaltevenus.Text = "$" + revenue.ToString("0.00");

                        }
                        else
                        {
                            dashboard_totaltevenus.Text = "$0.00";
                        }


                    }

                }
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
