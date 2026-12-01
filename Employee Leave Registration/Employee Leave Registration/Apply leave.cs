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
    public partial class Apply_leave : Form
    {
        SqlConnection conn;
        public Apply_leave(string emp_id)
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER;Initial Catalog=GrifindoLanka_Toys;Integrated Security=True;TrustServerCertificate=True");
            textBox_EmpID.Text = emp_id;

            conn.Open();
            SqlCommand cmd = new SqlCommand("select Emp_Name from Employee_Details where Emp_ID='" + textBox_EmpID.Text + "'", conn);
            SqlDataReader da = cmd.ExecuteReader();

            while (da.Read())
            {
                this.textBox_EmpName.Text = da.GetValue(0).ToString();
               // this.textBox_AvailableDays.Text = da.GetValue(0).ToString();

            }
            da.Close();

            
            conn.Close();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Apply_leave_Load(object sender, EventArgs e)
        {
           

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Leave_Management frm = new Leave_Management(textBox_EmpID.Text);
            frm.Show();
        }

        private void comboBox_LeaveType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_LeaveType.SelectedIndex < 0)
                return;
            conn.Open();
            textBox_AvailableDays.Text = "0";
            string combo_value = comboBox_LeaveType.SelectedItem.ToString();
            SqlCommand cmd1 = new SqlCommand("select no_of_days from Leave_Details where Emp_ID='" + textBox_EmpID.Text + "' and Leave_Type='" + combo_value + "'", conn);
            SqlDataReader da1 = cmd1.ExecuteReader();

            

            while (da1.Read())
            {
                string type = da1.GetValue(0).ToString();
                string no_of_days = da1.GetValue(0).ToString();
                textBox_AvailableDays.Text = no_of_days;
                

            }
            da1.Close();
            conn.Close();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox_noofdays.Text=="")
            {
                MessageBox.Show("Please Select Valid Dates.", "No Date Selected", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime T1 = DateTime.Today;
            DateTime T2 = dateTimePicker_Start.Value;
           if( T2.Subtract(T1).Days < 7 && comboBox_LeaveType.SelectedItem=="Annual Leave")
           {
               MessageBox.Show(" Annual leaves can be applied before 7 days prior to the leave date.","Leave Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
               return;
           }
            conn.Open();
            SqlCommand cmd = new SqlCommand("Insert into Employee_Leave(Emp_ID,Leave_Type,Startdate,EndDate,Leave_status,No_Of_Days) Values(@Emp_ID,@Leave_Type,@Startdate,@EndDate,@Leave_status,@No_Of_Days)", conn);
            cmd.Parameters.AddWithValue("@Emp_ID", textBox_EmpID.Text);
            cmd.Parameters.AddWithValue("@Leave_Type", comboBox_LeaveType.SelectedItem);
            cmd.Parameters.AddWithValue("@StartDate", dateTimePicker_Start.Value);
            cmd.Parameters.AddWithValue("@EndDate", dateTimePicker_End.Value);
            cmd.Parameters.AddWithValue("@Leave_status", "Pending");
            cmd.Parameters.AddWithValue("@No_Of_Days", textBox_noofdays.Text);

            try
            {
                int result = cmd.ExecuteNonQuery();
                MessageBox.Show("Record Applied Succesfully", "Apply Leave", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                textBox_AvailableDays.Text = String.Empty;
                comboBox_LeaveType.SelectedIndex = -1;
                dateTimePicker_Start.Value = DateTime.Today;
                dateTimePicker_End.Value = DateTime.Today;
                textBox_noofdays.Text = string.Empty;
            }
            catch (Exception e1)
            {
                MessageBox.Show("Record Not added Erorr :" + e1.Message, "Register Employee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();

        }

        private void dateTimePicker_Start_ValueChanged(object sender, EventArgs e)
        {
            DateTime T1 = dateTimePicker_End.Value;
            DateTime T2 = dateTimePicker_Start.Value;

            textBox_noofdays.Text = "" + T1.Subtract(T2).TotalDays;
        }

        private void dateTimePicker_End_ValueChanged(object sender, EventArgs e)
        {
            DateTime T1 = dateTimePicker_End.Value;
            DateTime T2 = dateTimePicker_Start.Value;

            textBox_noofdays.Text = "" + T1.Subtract(T2).TotalDays;

            if (T1.Subtract(T2).TotalDays < 0)
                MessageBox.Show("Start date cannot be greater than End date", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox_AvailableDays.Text = String.Empty;
            comboBox_LeaveType.SelectedIndex = -1;
            dateTimePicker_Start.Value = DateTime.Today;
            dateTimePicker_End.Value = DateTime.Today;
            textBox_noofdays.Text = string.Empty;
        }
    }
}

