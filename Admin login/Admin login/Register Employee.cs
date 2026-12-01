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
    public partial class Register_Employee : Form
    {
        SqlConnection conn;
        public Register_Employee()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER;Initial Catalog=GrifindoLanka_Toys;Integrated Security=True;TrustServerCertificate=True");
            //conn.Open();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox_Emp_ID.Text = String.Empty;
            textBox_Emp_Name.Text = string.Empty;
            textBox_Password.Text = string.Empty;
            textBox_Address.Text = string.Empty;
            textBox_Job.Text = string.Empty;
            textBox_Rstart.Text = string.Empty;
            textBox_REnd.Text = string.Empty;
            dateTimePickerDOJ.Value = DateTime.Today;
            radioButtonMale.Checked = true;  
            radioButtonFemale.Checked = false;

         
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Categories frm = new Categories();
            frm.Show();
           

        }

        private void employee_DetailsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.employee_DetailsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.grifindoLanka_ToysDataSet);
            

        }

        private void Register_Employee_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'grifindoLanka_ToysDataSet.Employee_Details' table. You can move, or remove it, as needed.
            this.employee_DetailsTableAdapter.Fill(this.grifindoLanka_ToysDataSet.Employee_Details);

        }

        private void button_Save_Click(object sender, EventArgs e)
        {
           
            if (textBox_Emp_ID.Text == "")
            {
                MessageBox.Show("Employee ID can not be null", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (textBox_Emp_Name.Text == "")
            {
                MessageBox.Show("Employee Name can not be null", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (textBox_Address.Text == "")
            {
                MessageBox.Show("Address can not be null", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (textBox_Password.Text == "")
            {
                MessageBox.Show("Password can not be null", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (textBox_Job.Text == "")
            {
                MessageBox.Show("Job can not be null", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (textBox_Rstart.Text == "")
            {
                MessageBox.Show("Roaster Start Time can not be null", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (textBox_REnd.Text == "")
            {
                MessageBox.Show("Roaster End Time can not be null", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            
            conn.Open();
            string gender = "Male";
                if(radioButtonFemale.Checked==true)
                    gender = "Female";
            SqlCommand cmd = new SqlCommand("Insert into Employee_Details(Emp_ID,Emp_Name,Emp_Address,Gender,Job,Roaster_Start_Time,Roaster_End_Time,Joined_Date) Values(@Emp_ID,@Emp_Name,@Emp_Address,@Gender,@Job,@Roaster_Start_Time,@Roaster_End_Time,@Joined_Date)", conn);
            cmd.Parameters.AddWithValue("@Emp_ID", textBox_Emp_ID.Text);
            cmd.Parameters.AddWithValue("@Emp_Name", textBox_Emp_Name.Text);
            cmd.Parameters.AddWithValue("@Emp_Address", textBox_Address.Text);

            cmd.Parameters.AddWithValue("@Gender",gender);
            cmd.Parameters.AddWithValue("@Job",textBox_Job.Text);
            cmd.Parameters.AddWithValue("@Roaster_Start_Time",textBox_Rstart.Text);
            cmd.Parameters.AddWithValue("@Roaster_End_Time",textBox_REnd.Text );
            cmd.Parameters.AddWithValue("@Joined_Date",dateTimePickerDOJ.Value);
           
            try
            {
                int result = cmd.ExecuteNonQuery();
                MessageBox.Show("Record saved Succesfully", "Register Employee", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                textBox_Emp_ID.Focus();
            }
            catch (Exception e1)
            {
                MessageBox.Show("Record Not added Erorr :" + e1.Message, "Register Employee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();

            conn.Open();
            SqlCommand cmd1 = new SqlCommand("Insert into Login_Details(Username,User_Password) Values(@Username,@User_Password)", conn);
            cmd1.Parameters.AddWithValue("@Username", textBox_Emp_ID.Text);
            cmd1.Parameters.AddWithValue("User_Password", textBox_Password.Text);
            try
            {
                int result = cmd1.ExecuteNonQuery();
                MessageBox.Show("Login Record saved Succesfully", "Register Employee", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                textBox_Emp_ID.Focus();
            }
            catch (Exception e2)
            {
                MessageBox.Show("Login Record Not added Erorr :" + e2.Message, "Register Employee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();
        }
    }
}
