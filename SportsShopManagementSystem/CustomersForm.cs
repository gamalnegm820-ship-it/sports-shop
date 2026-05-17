using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SportsShopManagementSystem
{
    public partial class CustomersForm : UserControl
    {
        public CustomersForm()
        {
            InitializeComponent();
            displayCustomers();
        }
        public void displayCustomers()
        {
            customerslist cData = new customerslist();
            List<customerslist> listData = cData.customerlistData();
            dataGridView1.DataSource = listData;
        }
    }
}
