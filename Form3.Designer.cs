namespace Student_Management_System
{
    partial class frmRegStu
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
            this.lblfstname = new System.Windows.Forms.Label();
            this.lbldob = new System.Windows.Forms.Label();
            this.lbllstname = new System.Windows.Forms.Label();
            this.lblgen = new System.Windows.Forms.Label();
            this.txtfstname = new System.Windows.Forms.TextBox();
            this.txtlstname = new System.Windows.Forms.TextBox();
            this.dob = new System.Windows.Forms.DateTimePicker();
            this.rdbmale = new System.Windows.Forms.RadioButton();
            this.rdbfemale = new System.Windows.Forms.RadioButton();
            this.rdbother = new System.Windows.Forms.RadioButton();
            this.grpbd = new System.Windows.Forms.GroupBox();
            this.txtnic = new System.Windows.Forms.TextBox();
            this.lblnic = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtemail = new System.Windows.Forms.TextBox();
            this.txtaddress = new System.Windows.Forms.TextBox();
            this.lblemail = new System.Windows.Forms.Label();
            this.lbladdress = new System.Windows.Forms.Label();
            this.lblmobile = new System.Windows.Forms.Label();
            this.txtmobile = new System.Windows.Forms.TextBox();
            this.grpcd = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblfname = new System.Windows.Forms.Label();
            this.lblmname = new System.Windows.Forms.Label();
            this.lblconno = new System.Windows.Forms.Label();
            this.txtconno = new System.Windows.Forms.TextBox();
            this.txtmname = new System.Windows.Forms.TextBox();
            this.txtfname = new System.Windows.Forms.TextBox();
            this.grppd = new System.Windows.Forms.GroupBox();
            this.btnclr = new System.Windows.Forms.Button();
            this.btnreg = new System.Windows.Forms.Button();
            this.studentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sMSDataSet2 = new Student_Management_System.SMSDataSet2();
            this.stuInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sMSDataSet4 = new Student_Management_System.SMSDataSet4();
            this.studentTableAdapter = new Student_Management_System.SMSDataSet2TableAdapters.StudentTableAdapter();
            this.stuInfoTableAdapter = new Student_Management_System.SMSDataSet4TableAdapters.StuInfoTableAdapter();
            this.linklblview = new System.Windows.Forms.LinkLabel();
            this.btnlogout = new System.Windows.Forms.Button();
            this.btnmain = new System.Windows.Forms.Button();
            this.grpbd.SuspendLayout();
            this.grpcd.SuspendLayout();
            this.grppd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stuInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet4)).BeginInit();
            this.SuspendLayout();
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
            // lbldob
            // 
            this.lbldob.AutoSize = true;
            this.lbldob.Location = new System.Drawing.Point(8, 131);
            this.lbldob.Name = "lbldob";
            this.lbldob.Size = new System.Drawing.Size(112, 20);
            this.lbldob.TabIndex = 2;
            this.lbldob.Text = "Date of Birth";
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
            // lblgen
            // 
            this.lblgen.AutoSize = true;
            this.lblgen.Location = new System.Drawing.Point(8, 175);
            this.lblgen.Name = "lblgen";
            this.lblgen.Size = new System.Drawing.Size(69, 20);
            this.lblgen.TabIndex = 4;
            this.lblgen.Text = "Gender";
            // 
            // txtfstname
            // 
            this.txtfstname.BackColor = System.Drawing.Color.AliceBlue;
            this.txtfstname.Location = new System.Drawing.Point(172, 39);
            this.txtfstname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtfstname.Name = "txtfstname";
            this.txtfstname.Size = new System.Drawing.Size(389, 25);
            this.txtfstname.TabIndex = 2;
            // 
            // txtlstname
            // 
            this.txtlstname.BackColor = System.Drawing.Color.AliceBlue;
            this.txtlstname.Location = new System.Drawing.Point(172, 81);
            this.txtlstname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtlstname.Name = "txtlstname";
            this.txtlstname.Size = new System.Drawing.Size(389, 25);
            this.txtlstname.TabIndex = 3;
            // 
            // dob
            // 
            this.dob.CalendarMonthBackground = System.Drawing.Color.Aquamarine;
            this.dob.CalendarTitleBackColor = System.Drawing.Color.AliceBlue;
            this.dob.Location = new System.Drawing.Point(172, 125);
            this.dob.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dob.Name = "dob";
            this.dob.Size = new System.Drawing.Size(389, 25);
            this.dob.TabIndex = 4;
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
            this.grpbd.Location = new System.Drawing.Point(40, 146);
            this.grpbd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpbd.Name = "grpbd";
            this.grpbd.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpbd.Size = new System.Drawing.Size(573, 268);
            this.grpbd.TabIndex = 11;
            this.grpbd.TabStop = false;
            this.grpbd.Text = "Basic Details";
            // 
            // txtnic
            // 
            this.txtnic.BackColor = System.Drawing.Color.AliceBlue;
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
            this.lblnic.Size = new System.Drawing.Size(49, 20);
            this.lblnic.TabIndex = 9;
            this.lblnic.Text = "N.I.C";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 29);
            this.label2.TabIndex = 8;
            // 
            // txtemail
            // 
            this.txtemail.BackColor = System.Drawing.Color.AliceBlue;
            this.txtemail.Location = new System.Drawing.Point(172, 144);
            this.txtemail.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtemail.Name = "txtemail";
            this.txtemail.Size = new System.Drawing.Size(389, 25);
            this.txtemail.TabIndex = 9;
            // 
            // txtaddress
            // 
            this.txtaddress.BackColor = System.Drawing.Color.AliceBlue;
            this.txtaddress.Location = new System.Drawing.Point(172, 36);
            this.txtaddress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtaddress.Multiline = true;
            this.txtaddress.Name = "txtaddress";
            this.txtaddress.Size = new System.Drawing.Size(389, 76);
            this.txtaddress.TabIndex = 8;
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
            // lbladdress
            // 
            this.lbladdress.AutoSize = true;
            this.lbladdress.Location = new System.Drawing.Point(8, 40);
            this.lbladdress.Name = "lbladdress";
            this.lbladdress.Size = new System.Drawing.Size(75, 20);
            this.lbladdress.TabIndex = 10;
            this.lbladdress.Text = "Address";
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
            // txtmobile
            // 
            this.txtmobile.BackColor = System.Drawing.Color.AliceBlue;
            this.txtmobile.Location = new System.Drawing.Point(172, 209);
            this.txtmobile.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtmobile.MaxLength = 10;
            this.txtmobile.Name = "txtmobile";
            this.txtmobile.Size = new System.Drawing.Size(214, 25);
            this.txtmobile.TabIndex = 10;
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
            this.grpcd.Location = new System.Drawing.Point(664, 146);
            this.grpcd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpcd.Name = "grpcd";
            this.grpcd.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpcd.Size = new System.Drawing.Size(573, 268);
            this.grpcd.TabIndex = 13;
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
            // lblfname
            // 
            this.lblfname.AutoSize = true;
            this.lblfname.Location = new System.Drawing.Point(8, 59);
            this.lblfname.Name = "lblfname";
            this.lblfname.Size = new System.Drawing.Size(125, 22);
            this.lblfname.TabIndex = 14;
            this.lblfname.Text = "Father Name";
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
            // lblconno
            // 
            this.lblconno.AutoSize = true;
            this.lblconno.Location = new System.Drawing.Point(8, 174);
            this.lblconno.Name = "lblconno";
            this.lblconno.Size = new System.Drawing.Size(154, 22);
            this.lblconno.TabIndex = 16;
            this.lblconno.Text = "Contact Number";
            // 
            // txtconno
            // 
            this.txtconno.BackColor = System.Drawing.Color.AliceBlue;
            this.txtconno.Location = new System.Drawing.Point(172, 172);
            this.txtconno.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtconno.MaxLength = 10;
            this.txtconno.Name = "txtconno";
            this.txtconno.Size = new System.Drawing.Size(214, 28);
            this.txtconno.TabIndex = 14;
            // 
            // txtmname
            // 
            this.txtmname.BackColor = System.Drawing.Color.AliceBlue;
            this.txtmname.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtmname.Location = new System.Drawing.Point(172, 114);
            this.txtmname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtmname.MaxLength = 12;
            this.txtmname.Name = "txtmname";
            this.txtmname.Size = new System.Drawing.Size(383, 28);
            this.txtmname.TabIndex = 13;
            // 
            // txtfname
            // 
            this.txtfname.BackColor = System.Drawing.Color.AliceBlue;
            this.txtfname.Location = new System.Drawing.Point(172, 58);
            this.txtfname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtfname.Name = "txtfname";
            this.txtfname.Size = new System.Drawing.Size(383, 28);
            this.txtfname.TabIndex = 12;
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
            this.grppd.Location = new System.Drawing.Point(40, 436);
            this.grppd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grppd.Name = "grppd";
            this.grppd.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grppd.Size = new System.Drawing.Size(573, 241);
            this.grppd.TabIndex = 12;
            this.grppd.TabStop = false;
            this.grppd.Text = "Parent Details";
            // 
            // btnclr
            // 
            this.btnclr.BackColor = System.Drawing.Color.Transparent;
            this.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclr.ForeColor = System.Drawing.Color.Transparent;
            this.btnclr.Image = global::Student_Management_System.Properties.Resources.icons8_clear_50;
            this.btnclr.Location = new System.Drawing.Point(213, 771);
            this.btnclr.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnclr.Name = "btnclr";
            this.btnclr.Size = new System.Drawing.Size(99, 122);
            this.btnclr.TabIndex = 15;
            this.btnclr.UseVisualStyleBackColor = false;
            this.btnclr.Click += new System.EventHandler(this.btnclr_Click_1);
            // 
            // btnreg
            // 
            this.btnreg.BackColor = System.Drawing.Color.Transparent;
            this.btnreg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnreg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnreg.ForeColor = System.Drawing.Color.Black;
            this.btnreg.Image = global::Student_Management_System.Properties.Resources.icons8_register_641;
            this.btnreg.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnreg.Location = new System.Drawing.Point(575, 771);
            this.btnreg.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnreg.Name = "btnreg";
            this.btnreg.Size = new System.Drawing.Size(98, 122);
            this.btnreg.TabIndex = 16;
            this.btnreg.Text = "Register";
            this.btnreg.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnreg.UseVisualStyleBackColor = false;
            this.btnreg.Click += new System.EventHandler(this.btnreg_Click);
            // 
            // studentBindingSource
            // 
            this.studentBindingSource.DataMember = "Student";
            this.studentBindingSource.DataSource = this.sMSDataSet2;
            // 
            // sMSDataSet2
            // 
            this.sMSDataSet2.DataSetName = "SMSDataSet2";
            this.sMSDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // stuInfoBindingSource
            // 
            this.stuInfoBindingSource.DataMember = "StuInfo";
            this.stuInfoBindingSource.DataSource = this.sMSDataSet4;
            // 
            // sMSDataSet4
            // 
            this.sMSDataSet4.DataSetName = "SMSDataSet4";
            this.sMSDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // studentTableAdapter
            // 
            this.studentTableAdapter.ClearBeforeFill = true;
            // 
            // stuInfoTableAdapter
            // 
            this.stuInfoTableAdapter.ClearBeforeFill = true;
            // 
            // linklblview
            // 
            this.linklblview.AutoSize = true;
            this.linklblview.BackColor = System.Drawing.Color.Transparent;
            this.linklblview.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linklblview.LinkColor = System.Drawing.Color.Black;
            this.linklblview.Location = new System.Drawing.Point(1125, 9);
            this.linklblview.Name = "linklblview";
            this.linklblview.Size = new System.Drawing.Size(198, 20);
            this.linklblview.TabIndex = 18;
            this.linklblview.TabStop = true;
            this.linklblview.Text = "Add Course Qulification";
            this.linklblview.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linklblview_LinkClicked);
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.Transparent;
            this.btnlogout.BackgroundImage = global::Student_Management_System.Properties.Resources.icons8_logout_64;
            this.btnlogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.ForeColor = System.Drawing.Color.Transparent;
            this.btnlogout.Location = new System.Drawing.Point(966, 771);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(118, 122);
            this.btnlogout.TabIndex = 19;
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // btnmain
            // 
            this.btnmain.BackColor = System.Drawing.Color.Transparent;
            this.btnmain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmain.ForeColor = System.Drawing.Color.Transparent;
            this.btnmain.Image = global::Student_Management_System.Properties.Resources.icons8_top_menu_30;
            this.btnmain.Location = new System.Drawing.Point(14, 15);
            this.btnmain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnmain.Name = "btnmain";
            this.btnmain.Size = new System.Drawing.Size(63, 75);
            this.btnmain.TabIndex = 20;
            this.btnmain.UseVisualStyleBackColor = false;
            this.btnmain.Click += new System.EventHandler(this.btnmain_Click);
            // 
            // frmRegStu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Student_Management_System.Properties.Resources.images__5_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1335, 975);
            this.Controls.Add(this.btnmain);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.linklblview);
            this.Controls.Add(this.btnreg);
            this.Controls.Add(this.btnclr);
            this.Controls.Add(this.grppd);
            this.Controls.Add(this.grpcd);
            this.Controls.Add(this.grpbd);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmRegStu";
            this.Text = "Register Student";
            this.grpbd.ResumeLayout(false);
            this.grpbd.PerformLayout();
            this.grpcd.ResumeLayout(false);
            this.grpcd.PerformLayout();
            this.grppd.ResumeLayout(false);
            this.grppd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stuInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sMSDataSet4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblfstname;
        private System.Windows.Forms.Label lbldob;
        private System.Windows.Forms.Label lbllstname;
        private System.Windows.Forms.Label lblgen;
        private System.Windows.Forms.TextBox txtfstname;
        private System.Windows.Forms.TextBox txtlstname;
        private System.Windows.Forms.DateTimePicker dob;
        private System.Windows.Forms.RadioButton rdbmale;
        private System.Windows.Forms.RadioButton rdbfemale;
        private System.Windows.Forms.RadioButton rdbother;
        private System.Windows.Forms.GroupBox grpbd;
        private System.Windows.Forms.TextBox txtemail;
        private System.Windows.Forms.TextBox txtaddress;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.Label lbladdress;
        private System.Windows.Forms.Label lblmobile;
        private System.Windows.Forms.TextBox txtmobile;
        private System.Windows.Forms.GroupBox grpcd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblfname;
        private System.Windows.Forms.Label lblmname;
        private System.Windows.Forms.Label lblconno;
        private System.Windows.Forms.TextBox txtconno;
        private System.Windows.Forms.TextBox txtmname;
        private System.Windows.Forms.TextBox txtfname;
        private System.Windows.Forms.GroupBox grppd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblnic;
        private System.Windows.Forms.TextBox txtnic;
        private System.Windows.Forms.Button btnclr;
        private System.Windows.Forms.Button btnreg;
        private SMSDataSet2 sMSDataSet2;
        private System.Windows.Forms.BindingSource studentBindingSource;
        private SMSDataSet2TableAdapters.StudentTableAdapter studentTableAdapter;
        private SMSDataSet4 sMSDataSet4;
        private System.Windows.Forms.BindingSource stuInfoBindingSource;
        private SMSDataSet4TableAdapters.StuInfoTableAdapter stuInfoTableAdapter;
        private System.Windows.Forms.LinkLabel linklblview;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btnmain;
    }
}