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
    public partial class View_Leave : Form
    {
        SqlConnection conn;
        
        string employee_id = "";
        public View_Leave(string emp_id)
        {
            InitializeComponent();
            employee_id = emp_id;
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER;Initial Catalog=GrifindoLanka_Toys;Integrated Security=True;TrustServerCertificate=True");
        }

        private void employee_LeaveBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.employee_LeaveBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.grifindoLanka_ToysDataSet1);

        }

        private void View_Leave_Load(object sender, EventArgs e)
        {            
            // TODO: This line of code loads data into the 'grifindoLanka_ToysDataSet1.Employee_Leave' table. You can move, or remove it, as needed.
            //this.employee_LeaveTableAdapter.Fill(this.grifindoLanka_ToysDataSet1.Employee_Leave);

            conn.Open();
            string sql = "select * from Emp_Leave_View where Emp_ID='" + employee_id + "'";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader da = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(da);
            this.employee_LeaveDataGridView.DataSource = dt;
            conn.Close();
           

        }

        private void bindingNavigatorMoveFirstItem_Click(object sender, EventArgs e)
        {

        }

        private void employee_LeaveDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Leave_Management frm = new Leave_Management(employee_id);
            frm.Show();
        }

        private void employee_LeaveBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.employee_LeaveBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.grifindoLanka_ToysDataSet1);

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {

        }

        private void employee_LeaveDataGridView_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            var grid = (DataGridView)sender;
            

            if (grid.Columns[e.ColumnIndex].Name != "DeleteColumn")
                return;

            DataTable dt = (DataTable)grid.DataSource;
            string leave_id = dt.Rows[e.RowIndex]["Leave_ID"].ToString();
            string status = dt.Rows[e.RowIndex]["Leave_Status"].ToString();

            if (status != "Pending")
            {
                MessageBox.Show("You cannot Delete Approved or Rejected Leave", "Delete Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show("Do you really want to delete leave ID " + leave_id + " ?", "Delete Leave", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("Delete from  Employee_Leave where Leave_ID=" + leave_id, conn);

                    try
                    {
                        int result = cmd.ExecuteNonQuery();


                    }
                    catch (Exception e1)
                    {
                        MessageBox.Show("Record Not Deleted Erorr :" + e1.Message, "Leave Aproval", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    conn.Close();
                    View_Leave_Load(null, null);
                    this.employee_LeaveDataGridView.Update();
                    this.employee_LeaveDataGridView.Refresh();
                }
            }
        }
    }
}
