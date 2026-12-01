using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_Leave_Registration
{
    public partial class Leave_Management : Form
    {
        string employee_id = "";
        public Leave_Management(string emp_id)
        {
            InitializeComponent();
            employee_id = emp_id;
        }

        public Leave_Management()
        {
            // TODO: Complete member initialization
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_MarginChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Apply_leave frm = new Apply_leave(employee_id);
            this.Hide();
            frm.Show();
           
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Employee_Login frm = new Employee_Login();
            frm.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            View_Leave frm = new View_Leave(employee_id);
            this.Hide();
            frm.Show();
           
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
 