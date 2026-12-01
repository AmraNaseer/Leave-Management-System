using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Admin_login
{
    public partial class Admin_Login : Form
    {
        public Admin_Login()
        {
            InitializeComponent();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (TextBox_username.Text == "CHANGE_ME_ADMIN_USERNAME" && TextBox_Password.Text == "CHANGE_ME_ADMIN_PASSWORD" )
            {
            Categories frm = new Categories();
            frm.Show();
            this.Hide();
            }
           else
           {
                MessageBox.Show("Invalid Username or Password.Please Enter valid Username and Password", "Invalid Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {

            TextBox_username.Text = String.Empty;
            TextBox_Password.Text = String.Empty;
            TextBox_username.Focus();
          
         
        }
    }
}
