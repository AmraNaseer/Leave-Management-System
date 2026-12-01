namespace Admin_login
{
    partial class View_Employee
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(View_Employee));
            this.panel1 = new System.Windows.Forms.Panel();
            this.dateTimePicker_FromDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
            this.button_Submit = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_EmpID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.emp_Leave_ViewDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emp_Leave_ViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.grifindoLanka_ToysDataSet3 = new Admin_login.GrifindoLanka_ToysDataSet3();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.empLeaveViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.grifindoLanka_ToysDataSet2 = new Admin_login.GrifindoLanka_ToysDataSet2();
            this.panel3 = new System.Windows.Forms.Panel();
            this.emp_Leave_ViewTableAdapter = new Admin_login.GrifindoLanka_ToysDataSet2TableAdapters.Emp_Leave_ViewTableAdapter();
            this.emp_Leave_ViewTableAdapter1 = new Admin_login.GrifindoLanka_ToysDataSet3TableAdapters.Emp_Leave_ViewTableAdapter();
            this.tableAdapterManager = new Admin_login.GrifindoLanka_ToysDataSet3TableAdapters.TableAdapterManager();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.emp_Leave_ViewDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emp_Leave_ViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLanka_ToysDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.empLeaveViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLanka_ToysDataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.GhostWhite;
            this.panel1.Controls.Add(this.dateTimePicker_FromDate);
            this.panel1.Controls.Add(this.dateTimePicker_EndDate);
            this.panel1.Controls.Add(this.button_Submit);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.textBox_EmpID);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.emp_Leave_ViewDataGridView);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(16, 15);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(2392, 1481);
            this.panel1.TabIndex = 0;
            // 
            // dateTimePicker_FromDate
            // 
            this.dateTimePicker_FromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker_FromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker_FromDate.Location = new System.Drawing.Point(1405, 414);
            this.dateTimePicker_FromDate.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker_FromDate.Name = "dateTimePicker_FromDate";
            this.dateTimePicker_FromDate.Size = new System.Drawing.Size(447, 49);
            this.dateTimePicker_FromDate.TabIndex = 44;
            // 
            // dateTimePicker_EndDate
            // 
            this.dateTimePicker_EndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker_EndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker_EndDate.Location = new System.Drawing.Point(1405, 521);
            this.dateTimePicker_EndDate.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker_EndDate.Name = "dateTimePicker_EndDate";
            this.dateTimePicker_EndDate.Size = new System.Drawing.Size(447, 49);
            this.dateTimePicker_EndDate.TabIndex = 43;
            // 
            // button_Submit
            // 
            this.button_Submit.BackColor = System.Drawing.Color.Indigo;
            this.button_Submit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_Submit.Font = new System.Drawing.Font("Times New Roman", 14.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Submit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button_Submit.Location = new System.Drawing.Point(2052, 417);
            this.button_Submit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_Submit.Name = "button_Submit";
            this.button_Submit.Size = new System.Drawing.Size(213, 87);
            this.button_Submit.TabIndex = 29;
            this.button_Submit.Text = "Submit";
            this.button_Submit.UseVisualStyleBackColor = true;
            this.button_Submit.Click += new System.EventHandler(this.button_Submit_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1065, 523);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(267, 48);
            this.label3.TabIndex = 26;
            this.label3.Text = "End_Date :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1065, 417);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(284, 48);
            this.label2.TabIndex = 25;
            this.label2.Text = "From Date :";
            // 
            // textBox_EmpID
            // 
            this.textBox_EmpID.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox_EmpID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_EmpID.Location = new System.Drawing.Point(483, 417);
            this.textBox_EmpID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_EmpID.Name = "textBox_EmpID";
            this.textBox_EmpID.Size = new System.Drawing.Size(448, 53);
            this.textBox_EmpID.TabIndex = 24;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(115, 424);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(323, 48);
            this.label1.TabIndex = 23;
            this.label1.Text = "Employee ID:";
            // 
            // emp_Leave_ViewDataGridView
            // 
            this.emp_Leave_ViewDataGridView.AutoGenerateColumns = false;
            this.emp_Leave_ViewDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.emp_Leave_ViewDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8});
            this.emp_Leave_ViewDataGridView.DataSource = this.emp_Leave_ViewBindingSource;
            this.emp_Leave_ViewDataGridView.Location = new System.Drawing.Point(29, 632);
            this.emp_Leave_ViewDataGridView.Margin = new System.Windows.Forms.Padding(4);
            this.emp_Leave_ViewDataGridView.Name = "emp_Leave_ViewDataGridView";
            this.emp_Leave_ViewDataGridView.RowTemplate.Height = 33;
            this.emp_Leave_ViewDataGridView.Size = new System.Drawing.Size(2339, 753);
            this.emp_Leave_ViewDataGridView.TabIndex = 22;
            this.emp_Leave_ViewDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.emp_Leave_ViewDataGridView_CellContentClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Emp_Name";
            this.dataGridViewTextBoxColumn1.HeaderText = "Emp_Name";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Emp_ID";
            this.dataGridViewTextBoxColumn2.HeaderText = "Emp_ID";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Leave_type";
            this.dataGridViewTextBoxColumn3.HeaderText = "Leave_type";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "no_of_days";
            this.dataGridViewTextBoxColumn4.HeaderText = "no_of_days";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "StartDate";
            this.dataGridViewTextBoxColumn5.HeaderText = "StartDate";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "EndDate";
            this.dataGridViewTextBoxColumn6.HeaderText = "EndDate";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Leave_Status";
            this.dataGridViewTextBoxColumn7.HeaderText = "Leave_Status";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Leave_ID";
            this.dataGridViewTextBoxColumn8.HeaderText = "Leave_ID";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // emp_Leave_ViewBindingSource
            // 
            this.emp_Leave_ViewBindingSource.DataMember = "Emp_Leave_View";
            this.emp_Leave_ViewBindingSource.DataSource = this.grifindoLanka_ToysDataSet3;
            // 
            // grifindoLanka_ToysDataSet3
            // 
            this.grifindoLanka_ToysDataSet3.DataSetName = "GrifindoLanka_ToysDataSet3";
            this.grifindoLanka_ToysDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(436, 83);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(451, 289);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 22;
            this.pictureBox1.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.Control;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label8.Font = new System.Drawing.Font("Maiandra GD", 25.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Indigo;
            this.label8.Location = new System.Drawing.Point(893, 155);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(778, 105);
            this.label8.TabIndex = 21;
            this.label8.Text = "View Leave Details";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Indigo;
            this.panel2.Controls.Add(this.linkLabel1);
            this.panel2.Controls.Add(this.pictureBox5);
            this.panel2.Controls.Add(this.Label6);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(2392, 76);
            this.panel2.TabIndex = 2;
            // 
            // linkLabel1
            // 
            this.linkLabel1.ActiveLinkColor = System.Drawing.Color.DimGray;
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.LinkColor = System.Drawing.Color.LightGray;
            this.linkLabel1.Location = new System.Drawing.Point(1985, 0);
            this.linkLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(105, 54);
            this.linkLabel1.TabIndex = 24;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Exit";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(29, -1);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(80, 71);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 21;
            this.pictureBox5.TabStop = false;
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.BackColor = System.Drawing.Color.Transparent;
            this.Label6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Label6.Font = new System.Drawing.Font("Lucida Calligraphy", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.Label6.Location = new System.Drawing.Point(115, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(477, 52);
            this.Label6.TabIndex = 20;
            this.Label6.Text = "Grifindo Lanka Toys";
            // 
            // empLeaveViewBindingSource
            // 
            this.empLeaveViewBindingSource.DataMember = "Emp_Leave_View";
            this.empLeaveViewBindingSource.DataSource = this.grifindoLanka_ToysDataSet2;
            // 
            // grifindoLanka_ToysDataSet2
            // 
            this.grifindoLanka_ToysDataSet2.DataSetName = "GrifindoLanka_ToysDataSet2";
            this.grifindoLanka_ToysDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel3.Location = new System.Drawing.Point(16, 347);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(2408, 12);
            this.panel3.TabIndex = 23;
            // 
            // emp_Leave_ViewTableAdapter
            // 
            this.emp_Leave_ViewTableAdapter.ClearBeforeFill = true;
            // 
            // emp_Leave_ViewTableAdapter1
            // 
            this.emp_Leave_ViewTableAdapter1.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.UpdateOrder = Admin_login.GrifindoLanka_ToysDataSet3TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // View_Employee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Indigo;
            this.ClientSize = new System.Drawing.Size(2424, 1510);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "View_Employee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Employee";
            this.Load += new System.EventHandler(this.View_Employee_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.emp_Leave_ViewDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emp_Leave_ViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLanka_ToysDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.empLeaveViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLanka_ToysDataSet2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox5;
        internal System.Windows.Forms.Label Label6;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        internal System.Windows.Forms.Label label8;
        private GrifindoLanka_ToysDataSet2 grifindoLanka_ToysDataSet2;
        private System.Windows.Forms.BindingSource empLeaveViewBindingSource;
        private GrifindoLanka_ToysDataSet2TableAdapters.Emp_Leave_ViewTableAdapter emp_Leave_ViewTableAdapter;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private GrifindoLanka_ToysDataSet3 grifindoLanka_ToysDataSet3;
        private System.Windows.Forms.BindingSource emp_Leave_ViewBindingSource;
        private GrifindoLanka_ToysDataSet3TableAdapters.Emp_Leave_ViewTableAdapter emp_Leave_ViewTableAdapter1;
        private GrifindoLanka_ToysDataSet3TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView emp_Leave_ViewDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_EmpID;
        private System.Windows.Forms.Button button_Submit;
        private System.Windows.Forms.DateTimePicker dateTimePicker_FromDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_EndDate;
    }
}