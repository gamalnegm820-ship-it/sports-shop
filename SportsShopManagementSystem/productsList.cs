using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace SportsShopManagementSystem
{
    internal class productsList
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dell\Documents\SportsshopSystem.mdf;Integrated Security=True;Connect Timeout=30 ";
        public int ID { set; get; }
        public string productid{ set; get; }
        public string productname { set; get; }
        public string category { set; get; }
        public string stock { set; get; }
        public string price { set; get; }
        public string status { set; get; }
        public string image { set; get; }
        public string DateInsert { set; get; }
        public string DateUpdate { set; get; }

        public List<productsList> productListData()
        {
            List<productsList> listData = new List<productsList>();
            using (SqlConnection connecct = new SqlConnection(connection))
            {
                connecct.Open();
                string selectData = "SELECT * FROM products ";
                using (SqlCommand cmd = new SqlCommand(selectData, connecct))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        productsList cData = new productsList();
                        cData.ID = (int)reader["id"];
                        cData.productid = reader["productid"].ToString();
                        cData.productname = reader["productname"].ToString();
                        cData.category = reader["category"].ToString();
                        cData.stock = reader["stock"].ToString();
                        cData.price = reader["price"].ToString();
                        cData.status = reader["status"].ToString();
                        cData.image = reader["image"].ToString();
                       
                        cData.DateInsert = ((DateTime)reader["date_insert"]).ToString("MM-dd-yyyy");
                       /* cData.DateUpdate= ((DateTime)reader["date_update"]).ToString("MM-dd-yyyy");*/
                        listData.Add(cData);

                    }
                }

            }
            return listData;
        }

    }
}
