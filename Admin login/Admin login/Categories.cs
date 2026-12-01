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
    public partial class Categories : Form
    {
        public Categories()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Register_Employee frm= new Register_Employee();
            this.Hide();
            frm.ShowDialog();
           
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Leave_aprove fr = new Leave_aprove();
            this.Hide();
            fr.ShowDialog();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
           leave_update fr = new leave_update();
           this.Hide();
            fr.ShowDialog();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            View_Employee frm3 = new View_Employee();
            this.Hide();
            frm3.ShowDialog();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           Admin_Login frm = new Admin_Login();
            frm.Show();
            this.Hide();

        }
    }
}
