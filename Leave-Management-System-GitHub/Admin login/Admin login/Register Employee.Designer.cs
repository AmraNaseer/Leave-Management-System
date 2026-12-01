namespace Admin_login
{
    partial class Register_Employee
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
            System.Windows.Forms.Label emp_AddressLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register_Employee));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_Job = new System.Windows.Forms.TextBox();
            this.textBox_Address = new System.Windows.Forms.TextBox();
            this.textBox_Password = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.button_Reset = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.button_Save = new System.Windows.Forms.Button();
            this.grifindoLanka_ToysDataSet = new Admin_login.GrifindoLanka_ToysDataSet();
            this.employee_DetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.employee_DetailsTableAdapter = new Admin_login.GrifindoLanka_ToysDataSetTableAdapters.Employee_DetailsTableAdapter();
            this.tableAdapterManager = new Admin_login.GrifindoLanka_ToysDataSetTableAdapters.TableAdapterManager();
            this.textBox_Emp_ID = new System.Windows.Forms.TextBox();
            this.textBox_Emp_Name = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.dateTimePickerDOJ = new System.Windows.Forms.DateTimePicker();
            this.textBox_REnd = new System.Windows.Forms.TextBox();
            this.textBox_Rstart = new System.Windows.Forms.TextBox();
            this.radioButtonMale = new System.Windows.Forms.RadioButton();
            this.radioButtonFemale = new System.Windows.Forms.RadioButton();
            this.comboBox_R_start = new System.Windows.Forms.ComboBox();
            this.comboBox_R_End = new System.Windows.Forms.ComboBox();
            emp_AddressLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLanka_ToysDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employee_DetailsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // emp_AddressLabel
            // 
            emp_AddressLabel.AutoSize = true;
            emp_AddressLabel.Location = new System.Drawing.Point(1855, 321);
            emp_AddressLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            emp_AddressLabel.Name = "emp_AddressLabel";
            emp_AddressLabel.Size = new System.Drawing.Size(0, 32);
            emp_AddressLabel.TabIndex = 35;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Indigo;
            this.panel1.Controls.Add(this.pictureBox5);
            this.panel1.Controls.Add(this.Label6);
            this.panel1.Controls.Add(this.linkLabel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1927, 100);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(15, 14);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(80, 71);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 19;
            this.pictureBox5.TabStop = false;
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.BackColor = System.Drawing.Color.Transparent;
            this.Label6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Label6.Font = new System.Drawing.Font("Lucida Calligraphy", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.Label6.Location = new System.Drawing.Point(100, 14);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(477, 52);
            this.Label6.TabIndex = 18;
            this.Label6.Text = "Grifindo Lanka Toys";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.linkLabel1.LinkColor = System.Drawing.Color.Silver;
            this.linkLabel1.Location = new System.Drawing.Point(1661, 16);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(88, 46);
            this.linkLabel1.TabIndex = 30;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Exit";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(384, 388);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(323, 48);
            this.label1.TabIndex = 1;
            this.label1.Text = "Employee ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(392, 503);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(254, 48);
            this.label2.TabIndex = 2;
            this.label2.Text = "Password:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(392, 663);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(398, 48);
            this.label3.TabIndex = 3;
            this.label3.Text = "Employee Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(392, 756);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(218, 48);
            this.label4.TabIndex = 4;
            this.label4.Text = "Address:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(384, 999);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(226, 48);
            this.label5.TabIndex = 5;
            this.label5.Text = "Job Role:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(384, 1319);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(360, 48);
            this.label7.TabIndex = 6;
            this.label7.Text = "Date of Joined:";
            // 
            // textBox_Job
            // 
            this.textBox_Job.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox_Job.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Job.Location = new System.Drawing.Point(656, 994);
            this.textBox_Job.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_Job.Name = "textBox_Job";
            this.textBox_Job.Size = new System.Drawing.Size(845, 53);
            this.textBox_Job.TabIndex = 8;
            // 
            // textBox_Address
            // 
            this.textBox_Address.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox_Address.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Address.Location = new System.Drawing.Point(668, 751);
            this.textBox_Address.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_Address.Name = "textBox_Address";
            this.textBox_Address.Size = new System.Drawing.Size(833, 53);
            this.textBox_Address.TabIndex = 10;
            // 
            // textBox_Password
            // 
            this.textBox_Password.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox_Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Password.Location = new System.Drawing.Point(668, 498);
            this.textBox_Password.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_Password.Name = "textBox_Password";
            this.textBox_Password.Size = new System.Drawing.Size(833, 53);
            this.textBox_Password.TabIndex = 12;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Indigo;
            this.panel2.Location = new System.Drawing.Point(-4, 329);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1971, 12);
            this.panel2.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label8.Font = new System.Drawing.Font("Lucida Fax", 21.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Indigo;
            this.label8.Location = new System.Drawing.Point(519, 170);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(933, 83);
            this.label8.TabIndex = 19;
            this.label8.Text = "Employee Registration ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(271, 105);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(259, 216);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(-7, 601);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1969, 12);
            this.panel3.TabIndex = 21;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(392, 856);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(199, 48);
            this.label9.TabIndex = 24;
            this.label9.Text = "Gender:";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Black;
            this.panel4.Location = new System.Drawing.Point(1, 937);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1961, 17);
            this.panel4.TabIndex = 25;
            // 
            // button_Reset
            // 
            this.button_Reset.BackColor = System.Drawing.Color.DarkViolet;
            this.button_Reset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_Reset.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_Reset.Font = new System.Drawing.Font("Times New Roman", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Reset.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button_Reset.Location = new System.Drawing.Point(392, 1416);
            this.button_Reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_Reset.Name = "button_Reset";
            this.button_Reset.Size = new System.Drawing.Size(212, 74);
            this.button_Reset.TabIndex = 27;
            this.button_Reset.Text = "Reset";
            this.button_Reset.UseVisualStyleBackColor = false;
            this.button_Reset.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Indigo;
            this.panel5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel5.Location = new System.Drawing.Point(0, 1525);
            this.panel5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1927, 29);
            this.panel5.TabIndex = 28;
            // 
            // button_Save
            // 
            this.button_Save.BackColor = System.Drawing.Color.DarkViolet;
            this.button_Save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_Save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_Save.Font = new System.Drawing.Font("Times New Roman", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Save.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button_Save.Location = new System.Drawing.Point(1296, 1416);
            this.button_Save.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(207, 74);
            this.button_Save.TabIndex = 29;
            this.button_Save.Text = "Save";
            this.button_Save.UseVisualStyleBackColor = false;
            this.button_Save.Click += new System.EventHandler(this.button_Save_Click);
            // 
            // grifindoLanka_ToysDataSet
            // 
            this.grifindoLanka_ToysDataSet.DataSetName = "GrifindoLanka_ToysDataSet";
            this.grifindoLanka_ToysDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // employee_DetailsBindingSource
            // 
            this.employee_DetailsBindingSource.DataMember = "Employee_Details";
            this.employee_DetailsBindingSource.DataSource = this.grifindoLanka_ToysDataSet;
            // 
            // employee_DetailsTableAdapter
            // 
            this.employee_DetailsTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Employee_DetailsTableAdapter = this.employee_DetailsTableAdapter;
            this.tableAdapterManager.UpdateOrder = Admin_login.GrifindoLanka_ToysDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // textBox_Emp_ID
            // 
            this.textBox_Emp_ID.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox_Emp_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Emp_ID.Location = new System.Drawing.Point(743, 388);
            this.textBox_Emp_ID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_Emp_ID.Name = "textBox_Emp_ID";
            this.textBox_Emp_ID.Size = new System.Drawing.Size(759, 53);
            this.textBox_Emp_ID.TabIndex = 36;
            // 
            // textBox_Emp_Name
            // 
            this.textBox_Emp_Name.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox_Emp_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Emp_Name.Location = new System.Drawing.Point(833, 656);
            this.textBox_Emp_Name.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_Emp_Name.Name = "textBox_Emp_Name";
            this.textBox_Emp_Name.Size = new System.Drawing.Size(668, 53);
            this.textBox_Emp_Name.TabIndex = 37;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(384, 1116);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(459, 48);
            this.label10.TabIndex = 38;
            this.label10.Text = "Roaster Start Time:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(384, 1218);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(432, 48);
            this.label11.TabIndex = 39;
            this.label11.Text = "Roaster End Time:";
            // 
            // dateTimePickerDOJ
            // 
            this.dateTimePickerDOJ.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerDOJ.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerDOJ.Location = new System.Drawing.Point(833, 1319);
            this.dateTimePickerDOJ.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dateTimePickerDOJ.Name = "dateTimePickerDOJ";
            this.dateTimePickerDOJ.Size = new System.Drawing.Size(447, 49);
            this.dateTimePickerDOJ.TabIndex = 42;
            // 
            // textBox_REnd
            // 
            this.textBox_REnd.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox_REnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_REnd.Location = new System.Drawing.Point(927, 1218);
            this.textBox_REnd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_REnd.Name = "textBox_REnd";
            this.textBox_REnd.Size = new System.Drawing.Size(256, 60);
            this.textBox_REnd.TabIndex = 41;
            // 
            // textBox_Rstart
            // 
            this.textBox_Rstart.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox_Rstart.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Rstart.Location = new System.Drawing.Point(927, 1109);
            this.textBox_Rstart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_Rstart.Name = "textBox_Rstart";
            this.textBox_Rstart.Size = new System.Drawing.Size(256, 60);
            this.textBox_Rstart.TabIndex = 40;
            // 
            // radioButtonMale
            // 
            this.radioButtonMale.AutoSize = true;
            this.radioButtonMale.Checked = true;
            this.radioButtonMale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonMale.Location = new System.Drawing.Point(805, 859);
            this.radioButtonMale.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radioButtonMale.Name = "radioButtonMale";
            this.radioButtonMale.Size = new System.Drawing.Size(140, 46);
            this.radioButtonMale.TabIndex = 43;
            this.radioButtonMale.TabStop = true;
            this.radioButtonMale.Text = "Male";
            this.radioButtonMale.UseVisualStyleBackColor = true;
            // 
            // radioButtonFemale
            // 
            this.radioButtonFemale.AutoSize = true;
            this.radioButtonFemale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonFemale.Location = new System.Drawing.Point(1112, 857);
            this.radioButtonFemale.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radioButtonFemale.Name = "radioButtonFemale";
            this.radioButtonFemale.Size = new System.Drawing.Size(185, 46);
            this.radioButtonFemale.TabIndex = 44;
            this.radioButtonFemale.TabStop = true;
            this.radioButtonFemale.Text = "Female";
            this.radioButtonFemale.UseVisualStyleBackColor = true;
            // 
            // comboBox_R_start
            // 
            this.comboBox_R_start.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_R_start.FormattingEnabled = true;
            this.comboBox_R_start.Items.AddRange(new object[] {
            "a.m",
            "p.m"});
            this.comboBox_R_start.Location = new System.Drawing.Point(1208, 1109);
            this.comboBox_R_start.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBox_R_start.Name = "comboBox_R_start";
            this.comboBox_R_start.Size = new System.Drawing.Size(201, 54);
            this.comboBox_R_start.TabIndex = 46;
            this.comboBox_R_start.Text = "a.m";
            // 
            // comboBox_R_End
            // 
            this.comboBox_R_End.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_R_End.FormattingEnabled = true;
            this.comboBox_R_End.Items.AddRange(new object[] {
            "a.m",
            "p.m"});
            this.comboBox_R_End.Location = new System.Drawing.Point(1208, 1225);
            this.comboBox_R_End.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBox_R_End.Name = "comboBox_R_End";
            this.comboBox_R_End.Size = new System.Drawing.Size(201, 54);
            this.comboBox_R_End.TabIndex = 47;
            this.comboBox_R_End.Text = "p.m";
            // 
            // Register_Employee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1927, 1554);
            this.Controls.Add(this.comboBox_R_End);
            this.Controls.Add(this.comboBox_R_start);
            this.Controls.Add(this.radioButtonFemale);
            this.Controls.Add(this.radioButtonMale);
            this.Controls.Add(this.dateTimePickerDOJ);
            this.Controls.Add(this.textBox_REnd);
            this.Controls.Add(this.textBox_Rstart);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.textBox_Emp_Name);
            this.Controls.Add(this.textBox_Emp_ID);
            this.Controls.Add(emp_AddressLabel);
            this.Controls.Add(this.button_Save);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.button_Reset);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.textBox_Password);
            this.Controls.Add(this.textBox_Address);
            this.Controls.Add(this.textBox_Job);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Register_Employee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Register Employee";
            this.Load += new System.EventHandler(this.Register_Employee_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grifindoLanka_ToysDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employee_DetailsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        internal System.Windows.Forms.Label Label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_Job;
        private System.Windows.Forms.TextBox textBox_Address;
        private System.Windows.Forms.TextBox textBox_Password;
        private System.Windows.Forms.Panel panel2;
        internal System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button button_Reset;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button button_Save;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private GrifindoLanka_ToysDataSet grifindoLanka_ToysDataSet;
        private System.Windows.Forms.BindingSource employee_DetailsBindingSource;
        private GrifindoLanka_ToysDataSetTableAdapters.Employee_DetailsTableAdapter employee_DetailsTableAdapter;
        private GrifindoLanka_ToysDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox textBox_Emp_ID;
        private System.Windows.Forms.TextBox textBox_Emp_Name;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dateTimePickerDOJ;
        private System.Windows.Forms.TextBox textBox_REnd;
        private System.Windows.Forms.TextBox textBox_Rstart;
        private System.Windows.Forms.RadioButton radioButtonMale;
        private System.Windows.Forms.RadioButton radioButtonFemale;
        private System.Windows.Forms.ComboBox comboBox_R_start;
        private System.Windows.Forms.ComboBox comboBox_R_End;
    }
}