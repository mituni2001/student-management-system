namespace Student_Management_System
{
    partial class frmViewStu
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
            this.grppd = new System.Windows.Forms.GroupBox();
            this.txtfname = new System.Windows.Forms.TextBox();
            this.txtmname = new System.Windows.Forms.TextBox();
            this.txtconno = new System.Windows.Forms.TextBox();
            this.lblconno = new System.Windows.Forms.Label();
            this.lblmname = new System.Windows.Forms.Label();
            this.lblfname = new System.Windows.Forms.Label();
            this.grpcd = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtmobile = new System.Windows.Forms.TextBox();
            this.lblmobile = new System.Windows.Forms.Label();
            this.lbladdress = new System.Windows.Forms.Label();
            this.lblemail = new System.Windows.Forms.Label();
            this.txtaddress = new System.Windows.Forms.TextBox();
            this.txtemail = new System.Windows.Forms.TextBox();
            this.grpbd = new System.Windows.Forms.GroupBox();
            this.txtnic = new System.Windows.Forms.TextBox();
            this.lblnic = new System.Windows.Forms.Label();
            this.rdbother = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.rdbfemale = new System.Windows.Forms.RadioButton();
            this.rdbmale = new System.Windows.Forms.RadioButton();
            this.dob = new System.Windows.Forms.DateTimePicker();
            this.txtlstname = new System.Windows.Forms.TextBox();
            this.txtfstname = new System.Windows.Forms.TextBox();
            this.lblgen = new System.Windows.Forms.Label();
            this.lbllstname = new System.Windows.Forms.Label();
            this.lbldob = new System.Windows.Forms.Label();
            this.lblfstname = new System.Windows.Forms.Label();
            this.cmbregno = new System.Windows.Forms.ComboBox();
            this.stuInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sMSDataSet5 = new Student_Management_System.SMSDataSet5();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.stuInfoTableAdapter = new Student_Management_System.SMSDataSet5TableAdapters.StuInfoTableAdapter();
            this.sTinfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sMSDataSet6 = new Student_Management_System.SMSDataSet6();
            this.sTinfoBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.sMSDataSet8 = new Student_Management_System.SMSDataSet8();
            this.sTinfoTableAdapter = new Student_Management_System.SMSDataSet6TableAdapters.STinfoTableAdapter();
            this.sTinfoTableAdapter1 = new Student_Management_System.SMSDataSet8TableAdapters.STinfoTableAdapter();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.linklblAddrecord = new System.Windows.Forms.LinkLabel();
            this.grppd.SuspendLayout();
            this.grpcd.SuspendLayout();
            this.grpbd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stuInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sTinfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sTinfoBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet8)).BeginInit();
            this.SuspendLayout();
            // 
            // grppd
            // 
            this.grppd.BackColor = System.Drawing.Color.Transparent;
            this.grppd.Controls.Add(this.txtfname);
            this.grppd.Controls.Add(this.txtmname);
            this.grppd.Controls.Add(this.txtconno);
            this.grppd.Controls.Add(this.lblconno);
            this.grppd.Controls.Add(this.lblmname);
            this.grppd.Controls.Add(this.lblfname);
            this.grppd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grppd.Location = new System.Drawing.Point(680, 165);
            this.grppd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grppd.Name = "grppd";
            this.grppd.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grppd.Size = new System.Drawing.Size(567, 268);
            this.grppd.TabIndex = 16;
            this.grppd.TabStop = false;
            this.grppd.Text = "Parent Details";
            // 
            // txtfname
            // 
            this.txtfname.BackColor = System.Drawing.Color.GhostWhite;
            this.txtfname.Location = new System.Drawing.Point(172, 58);
            this.txtfname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtfname.Name = "txtfname";
            this.txtfname.Size = new System.Drawing.Size(383, 28);
            this.txtfname.TabIndex = 12;
            // 
            // txtmname
            // 
            this.txtmname.BackColor = System.Drawing.Color.GhostWhite;
            this.txtmname.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtmname.Location = new System.Drawing.Point(172, 114);
            this.txtmname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtmname.MaxLength = 12;
            this.txtmname.Name = "txtmname";
            this.txtmname.Size = new System.Drawing.Size(383, 28);
            this.txtmname.TabIndex = 13;
            // 
            // txtconno
            // 
            this.txtconno.BackColor = System.Drawing.Color.GhostWhite;
            this.txtconno.Location = new System.Drawing.Point(172, 172);
            this.txtconno.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtconno.MaxLength = 10;
            this.txtconno.Name = "txtconno";
            this.txtconno.Size = new System.Drawing.Size(214, 28);
            this.txtconno.TabIndex = 14;
            // 
            // lblconno
            // 
            this.lblconno.AutoSize = true;
            this.lblconno.Location = new System.Drawing.Point(8, 174);
            this.lblconno.Name = "lblconno";
            this.lblconno.Size = new System.Drawing.Size(154, 22);
            this.lblconno.TabIndex = 16;
            this.lblconno.Text = "Contact Number";
            // 
            // lblmname
            // 
            this.lblmname.AutoSize = true;
            this.lblmname.Location = new System.Drawing.Point(8, 115);
            this.lblmname.Name = "lblmname";
            this.lblmname.Size = new System.Drawing.Size(128, 22);
            this.lblmname.TabIndex = 15;
            this.lblmname.Text = "Mother Name";
            // 
            // lblfname
            // 
            this.lblfname.AutoSize = true;
            this.lblfname.Location = new System.Drawing.Point(8, 59);
            this.lblfname.Name = "lblfname";
            this.lblfname.Size = new System.Drawing.Size(125, 22);
            this.lblfname.TabIndex = 14;
            this.lblfname.Text = "Father Name";
            // 
            // grpcd
            // 
            this.grpcd.BackColor = System.Drawing.Color.Transparent;
            this.grpcd.Controls.Add(this.label1);
            this.grpcd.Controls.Add(this.txtmobile);
            this.grpcd.Controls.Add(this.lblmobile);
            this.grpcd.Controls.Add(this.lbladdress);
            this.grpcd.Controls.Add(this.lblemail);
            this.grpcd.Controls.Add(this.txtaddress);
            this.grpcd.Controls.Add(this.txtemail);
            this.grpcd.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpcd.Location = new System.Drawing.Point(62, 455);
            this.grpcd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpcd.Name = "grpcd";
            this.grpcd.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpcd.Size = new System.Drawing.Size(573, 268);
            this.grpcd.TabIndex = 17;
            this.grpcd.TabStop = false;
            this.grpcd.Text = "Contact Details";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 29);
            this.label1.TabIndex = 1;
            // 
            // txtmobile
            // 
            this.txtmobile.BackColor = System.Drawing.Color.GhostWhite;
            this.txtmobile.Location = new System.Drawing.Point(172, 209);
            this.txtmobile.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtmobile.MaxLength = 10;
            this.txtmobile.Name = "txtmobile";
            this.txtmobile.Size = new System.Drawing.Size(214, 25);
            this.txtmobile.TabIndex = 10;
            // 
            // lblmobile
            // 
            this.lblmobile.AutoSize = true;
            this.lblmobile.Location = new System.Drawing.Point(8, 215);
            this.lblmobile.Name = "lblmobile";
            this.lblmobile.Size = new System.Drawing.Size(117, 20);
            this.lblmobile.TabIndex = 11;
            this.lblmobile.Text = "Mobile Phone";
            // 
            // lbladdress
            // 
            this.lbladdress.AutoSize = true;
            this.lbladdress.Location = new System.Drawing.Point(8, 40);
            this.lbladdress.Name = "lbladdress";
            this.lbladdress.Size = new System.Drawing.Size(75, 20);
            this.lbladdress.TabIndex = 10;
            this.lbladdress.Text = "Address";
            // 
            // lblemail
            // 
            this.lblemail.AutoSize = true;
            this.lblemail.Location = new System.Drawing.Point(8, 148);
            this.lblemail.Name = "lblemail";
            this.lblemail.Size = new System.Drawing.Size(53, 20);
            this.lblemail.TabIndex = 9;
            this.lblemail.Text = "Email";
            // 
            // txtaddress
            // 
            this.txtaddress.BackColor = System.Drawing.Color.GhostWhite;
            this.txtaddress.Location = new System.Drawing.Point(172, 36);
            this.txtaddress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtaddress.Multiline = true;
            this.txtaddress.Name = "txtaddress";
            this.txtaddress.Size = new System.Drawing.Size(389, 76);
            this.txtaddress.TabIndex = 8;
            // 
            // txtemail
            // 
            this.txtemail.BackColor = System.Drawing.Color.GhostWhite;
            this.txtemail.Location = new System.Drawing.Point(172, 144);
            this.txtemail.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtemail.Name = "txtemail";
            this.txtemail.Size = new System.Drawing.Size(389, 25);
            this.txtemail.TabIndex = 9;
            // 
            // grpbd
            // 
            this.grpbd.BackColor = System.Drawing.Color.Transparent;
            this.grpbd.Controls.Add(this.txtnic);
            this.grpbd.Controls.Add(this.lblnic);
            this.grpbd.Controls.Add(this.rdbother);
            this.grpbd.Controls.Add(this.label2);
            this.grpbd.Controls.Add(this.rdbfemale);
            this.grpbd.Controls.Add(this.rdbmale);
            this.grpbd.Controls.Add(this.dob);
            this.grpbd.Controls.Add(this.txtlstname);
            this.grpbd.Controls.Add(this.txtfstname);
            this.grpbd.Controls.Add(this.lblgen);
            this.grpbd.Controls.Add(this.lbllstname);
            this.grpbd.Controls.Add(this.lbldob);
            this.grpbd.Controls.Add(this.lblfstname);
            this.grpbd.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbd.Location = new System.Drawing.Point(62, 165);
            this.grpbd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpbd.Name = "grpbd";
            this.grpbd.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpbd.Size = new System.Drawing.Size(573, 268);
            this.grpbd.TabIndex = 15;
            this.grpbd.TabStop = false;
            this.grpbd.Text = "Basic Details";
            // 
            // txtnic
            // 
            this.txtnic.BackColor = System.Drawing.Color.GhostWhite;
            this.txtnic.Location = new System.Drawing.Point(172, 216);
            this.txtnic.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtnic.Name = "txtnic";
            this.txtnic.Size = new System.Drawing.Size(389, 25);
            this.txtnic.TabIndex = 10;
            // 
            // lblnic
            // 
            this.lblnic.AutoSize = true;
            this.lblnic.Location = new System.Drawing.Point(8, 220);
            this.lblnic.Name = "lblnic";
            this.lblnic.Size = new System.Drawing.Size(50, 20);
            this.lblnic.TabIndex = 9;
            this.lblnic.Text = "lblnic";
            // 
            // rdbother
            // 
            this.rdbother.AutoSize = true;
            this.rdbother.Location = new System.Drawing.Point(462, 172);
            this.rdbother.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rdbother.Name = "rdbother";
            this.rdbother.Size = new System.Drawing.Size(79, 24);
            this.rdbother.TabIndex = 7;
            this.rdbother.TabStop = true;
            this.rdbother.Text = "Other";
            this.rdbother.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 29);
            this.label2.TabIndex = 8;
            // 
            // rdbfemale
            // 
            this.rdbfemale.AutoSize = true;
            this.rdbfemale.Location = new System.Drawing.Point(303, 172);
            this.rdbfemale.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rdbfemale.Name = "rdbfemale";
            this.rdbfemale.Size = new System.Drawing.Size(93, 24);
            this.rdbfemale.TabIndex = 6;
            this.rdbfemale.TabStop = true;
            this.rdbfemale.Text = "Female";
            this.rdbfemale.UseVisualStyleBackColor = true;
            // 
            // rdbmale
            // 
            this.rdbmale.AutoSize = true;
            this.rdbmale.BackColor = System.Drawing.Color.Transparent;
            this.rdbmale.Location = new System.Drawing.Point(172, 172);
            this.rdbmale.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rdbmale.Name = "rdbmale";
            this.rdbmale.Size = new System.Drawing.Size(72, 24);
            this.rdbmale.TabIndex = 5;
            this.rdbmale.TabStop = true;
            this.rdbmale.Text = "Male";
            this.rdbmale.UseVisualStyleBackColor = false;
            // 
            // dob
            // 
            this.dob.Location = new System.Drawing.Point(172, 125);
            this.dob.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dob.Name = "dob";
            this.dob.Size = new System.Drawing.Size(389, 25);
            this.dob.TabIndex = 4;
            // 
            // txtlstname
            // 
            this.txtlstname.BackColor = System.Drawing.Color.GhostWhite;
            this.txtlstname.Location = new System.Drawing.Point(172, 81);
            this.txtlstname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtlstname.Name = "txtlstname";
            this.txtlstname.Size = new System.Drawing.Size(389, 25);
            this.txtlstname.TabIndex = 3;
            // 
            // txtfstname
            // 
            this.txtfstname.BackColor = System.Drawing.Color.GhostWhite;
            this.txtfstname.Location = new System.Drawing.Point(172, 39);
            this.txtfstname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtfstname.Name = "txtfstname";
            this.txtfstname.Size = new System.Drawing.Size(389, 25);
            this.txtfstname.TabIndex = 2;
            // 
            // lblgen
            // 
            this.lblgen.AutoSize = true;
            this.lblgen.Location = new System.Drawing.Point(8, 175);
            this.lblgen.Name = "lblgen";
            this.lblgen.Size = new System.Drawing.Size(69, 20);
            this.lblgen.TabIndex = 4;
            this.lblgen.Text = "Gender";
            // 
            // lbllstname
            // 
            this.lbllstname.AutoSize = true;
            this.lbllstname.Location = new System.Drawing.Point(8, 85);
            this.lbllstname.Name = "lbllstname";
            this.lbllstname.Size = new System.Drawing.Size(95, 20);
            this.lbllstname.TabIndex = 3;
            this.lbllstname.Text = "Last Name";
            // 
            // lbldob
            // 
            this.lbldob.AutoSize = true;
            this.lbldob.Location = new System.Drawing.Point(8, 131);
            this.lbldob.Name = "lbldob";
            this.lbldob.Size = new System.Drawing.Size(112, 20);
            this.lbldob.TabIndex = 2;
            this.lbldob.Text = "Date of Birth";
            // 
            // lblfstname
            // 
            this.lblfstname.AutoSize = true;
            this.lblfstname.Location = new System.Drawing.Point(8, 42);
            this.lblfstname.Name = "lblfstname";
            this.lblfstname.Size = new System.Drawing.Size(96, 20);
            this.lblfstname.TabIndex = 1;
            this.lblfstname.Text = "First Name";
            // 
            // cmbregno
            // 
            this.cmbregno.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.stuInfoBindingSource, "RegNo", true));
            this.cmbregno.DataSource = this.stuInfoBindingSource;
            this.cmbregno.DisplayMember = "RegNo";
            this.cmbregno.FormattingEnabled = true;
            this.cmbregno.Location = new System.Drawing.Point(632, 102);
            this.cmbregno.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbregno.Name = "cmbregno";
            this.cmbregno.Size = new System.Drawing.Size(178, 28);
            this.cmbregno.TabIndex = 19;
            this.cmbregno.SelectedIndexChanged += new System.EventHandler(this.cmbregno_SelectedIndexChanged_2);
            // 
            // stuInfoBindingSource
            // 
            this.stuInfoBindingSource.DataMember = "StuInfo";
            this.stuInfoBindingSource.DataSource = this.sMSDataSet5;
            // 
            // sMSDataSet5
            // 
            this.sMSDataSet5.DataSetName = "SMSDataSet5";
            this.sMSDataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.BackColor = System.Drawing.Color.Transparent;
            this.lblRegNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNo.Location = new System.Drawing.Point(504, 102);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(122, 29);
            this.lblRegNo.TabIndex = 20;
            this.lblRegNo.Text = "Reg Num";
            // 
            // stuInfoTableAdapter
            // 
            this.stuInfoTableAdapter.ClearBeforeFill = true;
            // 
            // sTinfoBindingSource
            // 
            this.sTinfoBindingSource.DataMember = "STinfo";
            this.sTinfoBindingSource.DataSource = this.sMSDataSet6;
            // 
            // sMSDataSet6
            // 
            this.sMSDataSet6.DataSetName = "SMSDataSet6";
            this.sMSDataSet6.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sTinfoBindingSource1
            // 
            this.sTinfoBindingSource1.DataMember = "STinfo";
            this.sTinfoBindingSource1.DataSource = this.sMSDataSet8;
            // 
            // sMSDataSet8
            // 
            this.sMSDataSet8.DataSetName = "SMSDataSet8";
            this.sMSDataSet8.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sTinfoTableAdapter
            // 
            this.sTinfoTableAdapter.ClearBeforeFill = true;
            // 
            // sTinfoTableAdapter1
            // 
            this.sTinfoTableAdapter1.ClearBeforeFill = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Transparent;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.Transparent;
            this.btnUpdate.Image = global::Student_Management_System.Properties.Resources.icons8_update_48;
            this.btnUpdate.Location = new System.Drawing.Point(359, 795);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(104, 112);
            this.btnUpdate.TabIndex = 22;
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.Transparent;
            this.btnDelete.Image = global::Student_Management_System.Properties.Resources.icons8_delete_64;
            this.btnDelete.Location = new System.Drawing.Point(783, 795);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(96, 112);
            this.btnDelete.TabIndex = 23;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.Transparent;
            this.btnlogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.ForeColor = System.Drawing.Color.Transparent;
            this.btnlogout.Image = global::Student_Management_System.Properties.Resources.icons8_next_page_50;
            this.btnlogout.Location = new System.Drawing.Point(1267, 15);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(63, 75);
            this.btnlogout.TabIndex = 25;
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // linklblAddrecord
            // 
            this.linklblAddrecord.AutoSize = true;
            this.linklblAddrecord.BackColor = System.Drawing.Color.Transparent;
            this.linklblAddrecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linklblAddrecord.LinkColor = System.Drawing.Color.Black;
            this.linklblAddrecord.Location = new System.Drawing.Point(16, 14);
            this.linklblAddrecord.Name = "linklblAddrecord";
            this.linklblAddrecord.Size = new System.Drawing.Size(104, 20);
            this.linklblAddrecord.TabIndex = 26;
            this.linklblAddrecord.TabStop = true;
            this.linklblAddrecord.Text = "Add Record";
            this.linklblAddrecord.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linklblAddrecord_LinkClicked);
            // 
            // frmViewStu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Student_Management_System.Properties.Resources.images__5_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1343, 1050);
            this.Controls.Add(this.linklblAddrecord);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.lblRegNo);
            this.Controls.Add(this.cmbregno);
            this.Controls.Add(this.grppd);
            this.Controls.Add(this.grpcd);
            this.Controls.Add(this.grpbd);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmViewStu";
            this.Load += new System.EventHandler(this.frmViewStu_Load_1);
            this.grppd.ResumeLayout(false);
            this.grppd.PerformLayout();
            this.grpcd.ResumeLayout(false);
            this.grpcd.PerformLayout();
            this.grpbd.ResumeLayout(false);
            this.grpbd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stuInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sTinfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sTinfoBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet8)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox grppd;
        private System.Windows.Forms.TextBox txtfname;
        private System.Windows.Forms.TextBox txtmname;
        private System.Windows.Forms.TextBox txtconno;
        private System.Windows.Forms.Label lblconno;
        private System.Windows.Forms.Label lblmname;
        private System.Windows.Forms.Label lblfname;
        private System.Windows.Forms.GroupBox grpcd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtmobile;
        private System.Windows.Forms.Label lblmobile;
        private System.Windows.Forms.Label lbladdress;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.TextBox txtaddress;
        private System.Windows.Forms.TextBox txtemail;
        private System.Windows.Forms.GroupBox grpbd;
        private System.Windows.Forms.TextBox txtnic;
        private System.Windows.Forms.Label lblnic;
        private System.Windows.Forms.RadioButton rdbother;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rdbfemale;
        private System.Windows.Forms.RadioButton rdbmale;
        private System.Windows.Forms.DateTimePicker dob;
        private System.Windows.Forms.TextBox txtlstname;
        private System.Windows.Forms.TextBox txtfstname;
        private System.Windows.Forms.Label lblgen;
        private System.Windows.Forms.Label lbllstname;
        private System.Windows.Forms.Label lbldob;
        private System.Windows.Forms.Label lblfstname;
        private System.Windows.Forms.ComboBox cmbregno;
        private System.Windows.Forms.Label lblRegNo;
        private SMSDataSet5 sMSDataSet5;
        private System.Windows.Forms.BindingSource stuInfoBindingSource;
        private SMSDataSet5TableAdapters.StuInfoTableAdapter stuInfoTableAdapter;
        private SMSDataSet6 sMSDataSet6;
        private System.Windows.Forms.BindingSource sTinfoBindingSource;
        private SMSDataSet6TableAdapters.STinfoTableAdapter sTinfoTableAdapter;
        private SMSDataSet8 sMSDataSet8;
        private System.Windows.Forms.BindingSource sTinfoBindingSource1;
        private SMSDataSet8TableAdapters.STinfoTableAdapter sTinfoTableAdapter1;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.LinkLabel linklblAddrecord;
    }
}