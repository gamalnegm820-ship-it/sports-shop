using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SportsShopManagementSystem
{
    public partial class cardproduct : UserControl
    {
        public cardproduct()
        {
            InitializeComponent();
        }
        public int id { set; get; }
        public string ProductId { set; get; }
        public string ProductName
        {
            get
            {
                return productname.Text;
            }

            set
            {
                productname.Text = value;

            }
        }

        public string Productstock
        {
            get
            {
                return stock.Text;
            }

            set
            {
                stock.Text = value;

            }
        }
        public string Productprice
        {
            get
            {
                return price.Text;
            }

            set
            {
                price.Text = value;

            }
        }
        public Image ProductImage
        {
            get
            {
                return pictureBox1.Image;
            }

            set
            {
                pictureBox1.Image = value;

            }
        }
        public string productQuantity
        {
            get
            {
                return quantity.Text;

            }
            set
            {
                quantity.Text = value;
            }
        }
        public string Category { set; get; }



        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void cardproduct_Load(object sender, EventArgs e)
        {

        }
        public event EventHandler selectCard = null;
        private void add_btn_Click(object sender, EventArgs e)
        {
            selectCard.Invoke(this, EventArgs.Empty);
        }
    }
}
