using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace SportsShopManagementSystem
{
    internal class categorieslist
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dell\Documents\SportsshopSystem.mdf;Integrated Security=True;Connect Timeout=30 ";
        public int ID { set; get; }
        public string category { set; get; }
        public string status { set; get; }
        public string DateInsert { set; get; }
        public List<categorieslist> categoriesListData()
        {
            List<categorieslist> listData = new List<categorieslist>();
            using (SqlConnection connecct = new SqlConnection(connection))
            {
                connecct.Open();
                string selectData = "SELECT * FROM categories ";
                using(SqlCommand cmd =new SqlCommand(selectData, connecct))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        categorieslist cData = new categorieslist();
                        cData.ID = (int)reader["id"];
                        cData.category = reader["category"].ToString();
                        cData.status = reader["status"].ToString();
                        cData.DateInsert = ((DateTime)reader["date_insert"]).ToString("MM-dd-yyyy");
                        listData.Add(cData);

                    }
                }

            }
            return listData;
        }
    }
}
