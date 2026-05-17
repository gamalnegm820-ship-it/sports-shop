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
    public partial class SignupForm : Form
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dell\Documents\SportsshopSystem.mdf;Integrated Security=True;Connect Timeout=30 ";
        public SignupForm()
        {
            InitializeComponent();
        }

        private void close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Exit?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form1 LoginForm = new Form1();
            LoginForm.Show();
            this.Hide();


        }

        private void signup_ShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            signup_Password.PasswordChar = signup_ShowPassword.Checked ? '\0' : '*';
            signup_confirmpassword.PasswordChar = signup_ShowPassword.Checked ? '\0' : '*';
        }

        private void signup_btn_Click(object sender, EventArgs e)
        {
            using(SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                string checkUsername = "SELECT * FROM users WHERE username = @usern";
                using(SqlCommand checkUsern=new SqlCommand(checkUsername, connect))
                {
                    checkUsern.Parameters.AddWithValue("@usern", signup_Username.Text.Trim());
                    SqlDataAdapter adapter = new SqlDataAdapter(checkUsern);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count != 0)
                    {
                        MessageBox.Show($"{signup_Username.Text.Trim()}was taken already", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    else if (signup_Password.Text.Trim().Length < 8)
                    {
                        MessageBox.Show("Invalid Password , at least 8 characters are reqquired", "Error Message",MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (signup_Password.Text.Trim()!= signup_confirmpassword.Text.Trim())
                    {
                        MessageBox.Show("Password Does not Match", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string insrtData = "INSERT INTO users(username,password,status,date_created)VALUES(@usern,@pass,@status,@date)";
                        using(SqlCommand cmd =new SqlCommand(insrtData, connect))
                        {
                            cmd.Parameters.AddWithValue("@usern", signup_Username.Text.Trim());
                            cmd.Parameters.AddWithValue("@pass", signup_Password.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", "Active");
                            DateTime today = DateTime.Now;
                            cmd.Parameters.AddWithValue("@date", today);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Registered successfully ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Form1 LoginForm = new Form1();
                            LoginForm.Show();
                            this.Hide();
                        }
                    }


                    
                }
                
            }
        }
    }
}
