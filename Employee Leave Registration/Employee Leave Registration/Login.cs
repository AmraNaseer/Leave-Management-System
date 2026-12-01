using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_Leave_Registration
{
    public partial class Employee_Login : Form
    { 
        SqlConnection conn;

        public Employee_Login()
        {
            InitializeComponent();
                    conn = new SqlConnection("Data Source=YOUR_SQL_SERVER;Initial Catalog=GrifindoLanka_Toys;Integrated Security=True;TrustServerCertificate=True");
        }

        private void Label6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd1 = new SqlCommand("select  User_password from login_Details where Username ='" + TextBox_EmpID.Text + "'", conn);
            SqlDataReader da1 = cmd1.ExecuteReader();
            string password = "";
            while (da1.Read())
            {
                 password = da1.GetValue(0).ToString();
            }

            conn.Close();

            if(textBox_Password.Text==password)
            {
                Leave_Management frm = new Leave_Management(TextBox_EmpID.Text);
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Incorrect Login Credential. Please Enter Correct Username or Password.", "Wrong Login Credentials!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
        }

        private void Employee_Login_Load(object sender, EventArgs e)
        {

        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            TextBox_EmpID.Text = String.Empty;
            textBox_Password.Text = String.Empty;
            TextBox_EmpID.Focus();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           
            this.Hide();

        }
    }
}
