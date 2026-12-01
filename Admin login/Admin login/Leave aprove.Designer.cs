namespace Admin_login
{
    partial class Leave_aprove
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Leave_aprove));
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.empNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.empIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.leavetypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noofdaysDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.startDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.leaveStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ApprovalColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.RejectColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Leave_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.empLeaveViewBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.grifindoLankaToysDataSet3BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.grifindoLanka_ToysDataSet3 = new Admin_login.GrifindoLanka_ToysDataSet3();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.empLeaveViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.emp_Leave_ViewTableAdapter = new Admin_login.GrifindoLanka_ToysDataSet2TableAdapters.Emp_Leave_ViewTableAdapter();
            this.emp_Leave_ViewTableAdapter1 = new Admin_login.GrifindoLanka_ToysDataSet3TableAdapters.Emp_Leave_ViewTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.empLeaveViewBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLankaToysDataSet3BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLanka_ToysDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.empLeaveViewBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(2092, 1064);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.empNameDataGridViewTextBoxColumn,
            this.empIDDataGridViewTextBoxColumn,
            this.leavetypeDataGridViewTextBoxColumn,
            this.noofdaysDataGridViewTextBoxColumn,
            this.startDateDataGridViewTextBoxColumn,
            this.endDateDataGridViewTextBoxColumn,
            this.leaveStatusDataGridViewTextBoxColumn,
            this.ApprovalColumn,
            this.RejectColumn,
            this.Leave_ID});
            this.dataGridView1.DataSource = this.empLeaveViewBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(22, 321);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(2057, 718);
            this.dataGridView1.TabIndex = 26;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // empNameDataGridViewTextBoxColumn
            // 
            this.empNameDataGridViewTextBoxColumn.DataPropertyName = "Emp_Name";
            this.empNameDataGridViewTextBoxColumn.HeaderText = "Emp_Name";
            this.empNameDataGridViewTextBoxColumn.Name = "empNameDataGridViewTextBoxColumn";
            // 
            // empIDDataGridViewTextBoxColumn
            // 
            this.empIDDataGridViewTextBoxColumn.DataPropertyName = "Emp_ID";
            this.empIDDataGridViewTextBoxColumn.HeaderText = "Emp_ID";
            this.empIDDataGridViewTextBoxColumn.Name = "empIDDataGridViewTextBoxColumn";
            // 
            // leavetypeDataGridViewTextBoxColumn
            // 
            this.leavetypeDataGridViewTextBoxColumn.DataPropertyName = "Leave_type";
            this.leavetypeDataGridViewTextBoxColumn.HeaderText = "Leave_type";
            this.leavetypeDataGridViewTextBoxColumn.Name = "leavetypeDataGridViewTextBoxColumn";
            // 
            // noofdaysDataGridViewTextBoxColumn
            // 
            this.noofdaysDataGridViewTextBoxColumn.DataPropertyName = "no_of_days";
            this.noofdaysDataGridViewTextBoxColumn.HeaderText = "no_of_days";
            this.noofdaysDataGridViewTextBoxColumn.Name = "noofdaysDataGridViewTextBoxColumn";
            // 
            // startDateDataGridViewTextBoxColumn
            // 
            this.startDateDataGridViewTextBoxColumn.DataPropertyName = "StartDate";
            this.startDateDataGridViewTextBoxColumn.HeaderText = "StartDate";
            this.startDateDataGridViewTextBoxColumn.Name = "startDateDataGridViewTextBoxColumn";
            // 
            // endDateDataGridViewTextBoxColumn
            // 
            this.endDateDataGridViewTextBoxColumn.DataPropertyName = "EndDate";
            this.endDateDataGridViewTextBoxColumn.HeaderText = "EndDate";
            this.endDateDataGridViewTextBoxColumn.Name = "endDateDataGridViewTextBoxColumn";
            // 
            // leaveStatusDataGridViewTextBoxColumn
            // 
            this.leaveStatusDataGridViewTextBoxColumn.DataPropertyName = "Leave_Status";
            this.leaveStatusDataGridViewTextBoxColumn.HeaderText = "Leave_Status";
            this.leaveStatusDataGridViewTextBoxColumn.Name = "leaveStatusDataGridViewTextBoxColumn";
            // 
            // ApprovalColumn
            // 
            this.ApprovalColumn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ApprovalColumn.HeaderText = "Approval";
            this.ApprovalColumn.Name = "ApprovalColumn";
            this.ApprovalColumn.Text = "Approve";
            this.ApprovalColumn.UseColumnTextForButtonValue = true;
            // 
            // RejectColumn
            // 
            this.RejectColumn.HeaderText = "Reject";
            this.RejectColumn.Name = "RejectColumn";
            this.RejectColumn.Text = "Reject";
            this.RejectColumn.UseColumnTextForButtonValue = true;
            // 
            // Leave_ID
            // 
            this.Leave_ID.DataPropertyName = "Leave_ID";
            this.Leave_ID.HeaderText = "Leave_ID";
            this.Leave_ID.Name = "Leave_ID";
            // 
            // empLeaveViewBindingSource1
            // 
            this.empLeaveViewBindingSource1.DataMember = "Emp_Leave_View";
            this.empLeaveViewBindingSource1.DataSource = this.grifindoLankaToysDataSet3BindingSource;
            // 
            // grifindoLankaToysDataSet3BindingSource
            // 
            this.grifindoLankaToysDataSet3BindingSource.DataSource = this.grifindoLanka_ToysDataSet3;
            this.grifindoLankaToysDataSet3BindingSource.Position = 0;
            // 
            // grifindoLanka_ToysDataSet3
            // 
            this.grifindoLanka_ToysDataSet3.DataSetName = "GrifindoLanka_ToysDataSet3";
            this.grifindoLanka_ToysDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel3.Location = new System.Drawing.Point(0, 302);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(2091, 10);
            this.panel3.TabIndex = 22;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(449, 73);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(246, 215);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.Control;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label8.Font = new System.Drawing.Font("Maiandra GD", 25.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Indigo;
            this.label8.Location = new System.Drawing.Point(700, 109);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(461, 82);
            this.label8.TabIndex = 20;
            this.label8.Text = "Leave Aprove\r\n";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Indigo;
            this.panel2.Controls.Add(this.pictureBox5);
            this.panel2.Controls.Add(this.Label6);
            this.panel2.Controls.Add(this.linkLabel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(2092, 67);
            this.panel2.TabIndex = 1;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(22, 0);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(60, 57);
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
            this.Label6.Location = new System.Drawing.Point(86, 0);
            this.Label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(385, 41);
            this.Label6.TabIndex = 20;
            this.Label6.Text = "Grifindo Lanka Toys";
            // 
            // linkLabel1
            // 
            this.linkLabel1.ActiveLinkColor = System.Drawing.Color.DimGray;
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.LinkColor = System.Drawing.Color.LightGray;
            this.linkLabel1.Location = new System.Drawing.Point(1686, 4);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(84, 42);
            this.linkLabel1.TabIndex = 23;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Exit";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // emp_Leave_ViewTableAdapter
            // 
            this.emp_Leave_ViewTableAdapter.ClearBeforeFill = true;
            // 
            // emp_Leave_ViewTableAdapter1
            // 
            this.emp_Leave_ViewTableAdapter1.ClearBeforeFill = true;
            // 
            // Leave_aprove
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Indigo;
            this.ClientSize = new System.Drawing.Size(2126, 1091);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Leave_aprove";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Aprove Leave";
            this.Load += new System.EventHandler(this.Leave_aprove_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.empLeaveViewBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLankaToysDataSet3BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLanka_ToysDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.empLeaveViewBindingSource)).EndInit();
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
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.BindingSource empLeaveViewBindingSource;
        private GrifindoLanka_ToysDataSet2TableAdapters.Emp_Leave_ViewTableAdapter emp_Leave_ViewTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource grifindoLankaToysDataSet3BindingSource;
        private GrifindoLanka_ToysDataSet3 grifindoLanka_ToysDataSet3;
        private System.Windows.Forms.BindingSource empLeaveViewBindingSource1;
        private GrifindoLanka_ToysDataSet3TableAdapters.Emp_Leave_ViewTableAdapter emp_Leave_ViewTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn empNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn empIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn leavetypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noofdaysDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn startDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn leaveStatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewButtonColumn ApprovalColumn;
        private System.Windows.Forms.DataGridViewButtonColumn RejectColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Leave_ID;
    }
}