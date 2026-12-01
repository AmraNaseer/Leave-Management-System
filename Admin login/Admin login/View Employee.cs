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
    public partial class View_Employee : Form
    {
        SqlConnection conn;
        public View_Employee()
        {
            InitializeComponent();
             conn = new SqlConnection("Data Source=YOUR_SQL_SERVER;Initial Catalog=GrifindoLanka_Toys;Integrated Security=True;TrustServerCertificate=True");
        }

        private void View_Employee_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'grifindoLanka_ToysDataSet3.Emp_Leave_View' table. You can move, or remove it, as needed.
            this.emp_Leave_ViewTableAdapter1.Fill(this.grifindoLanka_ToysDataSet3.Emp_Leave_View);
            // TODO: This line of code loads data into the 'grifindoLanka_ToysDataSet2.Emp_Leave_View' table. You can move, or remove it, as needed.
            //this.emp_Leave_ViewTableAdapter.Fill(this.grifindoLanka_ToysDataSet2.Emp_Leave_View);

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Categories frm = new Categories();
            frm.Show();
        }

        private void button_Submit_Click(object sender, EventArgs e)
        {
            conn.Open();
            string sql = "select * from Emp_Leave_View where Emp_ID='" + textBox_EmpID.Text + "' and StartDate >= '"+dateTimePicker_FromDate.Value.Date+"' and EndDate <= '"+dateTimePicker_EndDate.Value.Date+"'";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader da = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(da);
            this.emp_Leave_ViewDataGridView.DataSource = dt;
            conn.Close();
        }

        private void emp_Leave_ViewDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
