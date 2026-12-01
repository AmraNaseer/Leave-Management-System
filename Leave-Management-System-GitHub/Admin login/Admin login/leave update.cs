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

namespace Admin_login
{
    public partial class leave_update : Form
    {
        SqlConnection conn;
        public leave_update()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER;Initial Catalog=GrifindoLanka_Toys;Integrated Security=True;TrustServerCertificate=True");
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand("Insert into Leave_Details(Emp_ID,Leave_type,no_of_days) Values(@Emp_ID,@Leave_type,@no_of_days)", conn);
            cmd.Parameters.AddWithValue("@Emp_ID", textBox_EmpID.Text);
            cmd.Parameters.AddWithValue("@Leave_type", "Annual Leave");
            cmd.Parameters.AddWithValue("@no_of_days", textBox_annual.Text);

            try
            {
                int result = cmd.ExecuteNonQuery();
                //MessageBox.Show("Record saved Succesfully", "Register Employee", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                
            }
            catch (Exception e1)
            {
                MessageBox.Show("Record Not added Erorr :" + e1.Message, "Register Employee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            SqlCommand cmd1 = new SqlCommand("Insert into Leave_Details(Emp_ID,Leave_type,no_of_days) Values(@Emp_ID,@Leave_type,@no_of_days)", conn);
            cmd1.Parameters.AddWithValue("@Emp_ID", textBox_EmpID.Text);
            cmd1.Parameters.AddWithValue("@Leave_type", "Casual Leave");
            cmd1.Parameters.AddWithValue("@no_of_days", textBox_Casual.Text);

            try
            {
                int result = cmd1.ExecuteNonQuery();
                //MessageBox.Show("Record saved Succesfully", "Register Employee", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            }
            catch (Exception e1)
            {
                MessageBox.Show("Record Not added Erorr :" + e1.Message, "Leave Update", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            SqlCommand cmd2 = new SqlCommand("Insert into Leave_Details(Emp_ID,Leave_type,no_of_days) Values(@Emp_ID,@Leave_type,@no_of_days)", conn);
            cmd2.Parameters.AddWithValue("@Emp_ID", textBox_EmpID.Text);
            cmd2.Parameters.AddWithValue("@Leave_type", "Short Leave");
            cmd2.Parameters.AddWithValue("@no_of_days", textBox_Short.Text);

            try
            {
                int result = cmd2.ExecuteNonQuery();
                MessageBox.Show("Record saved Succesfully", "Leave Update", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            }
            catch (Exception e1)
            {
                MessageBox.Show("Record Not added Erorr :" + e1.Message, "Leave Update", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            conn.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Categories frm = new Categories();
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select Emp_Name from Employee_Details where Emp_ID='"+textBox_EmpID.Text+"'", conn);
            SqlDataReader da = cmd.ExecuteReader();

            while (da.Read())
            {
                this.textBox_Empname.Text = da.GetValue(0).ToString();
                
            }

            da.Close();
            textBox_annual.Text = "0";
            textBox_Casual.Text = "0";
            textBox_Short.Text = "0";
            SqlCommand cmd1 = new SqlCommand("select Leave_type,no_of_days from Leave_Details where Emp_ID='" + textBox_EmpID.Text + "'", conn);
            SqlDataReader da1 = cmd1.ExecuteReader();

            while (da1.Read())
            {
                string type = da1.GetValue(0).ToString();
                string no_of_days = da1.GetValue(1).ToString();

                if (type == "Annual Leave")
                    textBox_annual.Text = no_of_days;

                if (type == "Casual Leave")
                    textBox_Casual.Text = no_of_days;

                if (type == "Short Leave")
                    textBox_Short.Text = no_of_days;

            }
            da1.Close();
            conn.Close();
        }

        private void button_Reset_Click(object sender, EventArgs e)
        {
          textBox_EmpID.Text = String.Empty;
          textBox_Empname.Text = String.Empty;
          textBox_annual.Text = String.Empty;
          textBox_Casual.Text = String.Empty;
          textBox_Short.Text = String.Empty;
           

        }
    }
}
