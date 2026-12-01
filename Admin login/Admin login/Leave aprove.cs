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
    public partial class Leave_aprove : Form
    {
        SqlConnection conn;
        public Leave_aprove()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER;Initial Catalog=GrifindoLanka_Toys;Integrated Security=True;TrustServerCertificate=True");
            
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Leave_aprove_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'grifindoLanka_ToysDataSet3.Emp_Leave_View' table. You can move, or remove it, as needed.
            this.emp_Leave_ViewTableAdapter1.Fill(this.grifindoLanka_ToysDataSet3.Emp_Leave_View);
            // TODO: This line of code loads data into the 'grifindoLanka_ToysDataSet2.Emp_Leave_View' table. You can move, or remove it, as needed.
         
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Categories frm = new Categories();
            frm.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var grid = (DataGridView)sender;
            string status = "Pending";
            if (grid.Columns[e.ColumnIndex].Name == "ApprovalColumn")
                status = "Approved";

            if (grid.Columns[e.ColumnIndex].Name == "RejectColumn")
                status = "Rejected";

            string leave_id = this.grifindoLanka_ToysDataSet3.Tables[0].Rows[e.RowIndex].ItemArray[7].ToString();

            conn.Open();
            SqlCommand cmd = new SqlCommand("update  Employee_Leave set Leave_Status='"+status+"' where Leave_ID="+leave_id, conn);            

            try
            {
                int result = cmd.ExecuteNonQuery();
               
                
            }
            catch (Exception e1)
            {
                MessageBox.Show("Record Not Aproved or Rejected Erorr :" + e1.Message, "Leave Aproval", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();
            Leave_aprove_Load(null, null);
            this.dataGridView1.Update();
            this.dataGridView1.Refresh();
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
