using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace SportsShopManagementSystem
{
    internal class customerslist
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dell\Documents\SportsshopSystem.mdf;Integrated Security=True;Connect Timeout=30 ";
        public int id { get; set; }
        public string customerid { get; set; }

        public string productIds { get; set; }
        public string quantities { get; set; }
        public string prices{ get; set; }
        public string totalPrice { get; set; }
        public string dateOrder { get; set; }

         public  List<customerslist> customerlistData()
        {
            List<customerslist > listData = new List<customerslist>();
            using (SqlConnection connect =new SqlConnection(connection))
            {
                connect.Open();
                string selectData = "SELECT * FROM orders";
                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        customerslist cData= new customerslist();
                        cData.id = (int)reader["id"];
                        cData.customerid = reader["customerId"].ToString();
                        cData.productIds = reader["productIds"].ToString();
                        cData.quantities = reader["quantities"].ToString();
                        cData.prices = reader["prices"].ToString();
                        cData.totalPrice = reader["total"].ToString();
                        cData.dateOrder = ((DateTime) reader ["date_order"]).ToString("MM-d-yyyy");

                        listData.Add(cData);

                    }
                }
            }
            return listData;
        }
        public List<customerslist> todaysSalescustomerlistData()
        {
            List<customerslist> listData = new List<customerslist>();
            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                string selectData = "SELECT * FROM orders WHERE date_order =@date";
                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    DateTime today = DateTime.Now;
                    string getToday = today.ToString("yyyy-MM-dd");
                    cmd.Parameters.AddWithValue("@date", getToday);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        customerslist cData = new customerslist();
                        cData.id = (int)reader["id"];
                        cData.customerid = reader["customerId"].ToString();
                        cData.productIds = reader["productIds"].ToString();
                        cData.quantities = reader["quantities"].ToString();
                        cData.prices = reader["prices"].ToString();
                        cData.totalPrice = reader["total"].ToString();
                        cData.dateOrder = ((DateTime)reader["date_order"]).ToString("MM-d-yyyy");

                        listData.Add(cData);

                    }
                }
            }
            return listData;
        }

    }
}
