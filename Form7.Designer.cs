namespace Student_Management_System
{
    partial class Form7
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
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboxDuration = new System.Windows.Forms.ComboBox();
            this.lblDuration = new System.Windows.Forms.Label();
            this.cboxLevel = new System.Windows.Forms.ComboBox();
            this.lblLevel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboxCourse = new System.Windows.Forms.ComboBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsub3 = new System.Windows.Forms.TextBox();
            this.txtsub2 = new System.Windows.Forms.TextBox();
            this.txtsub1 = new System.Windows.Forms.TextBox();
            this.txtMaths = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cboxStream = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtresult3 = new System.Windows.Forms.TextBox();
            this.txtresult2 = new System.Windows.Forms.TextBox();
            this.txtresult1 = new System.Windows.Forms.TextBox();
            this.txtyear = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.txtEng = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtIndex = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.cmbregno = new System.Windows.Forms.ComboBox();
            this.btnmain = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.Transparent;
            this.btndelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndelete.ForeColor = System.Drawing.Color.Transparent;
            this.btndelete.Image = global::Student_Management_System.Properties.Resources.icons8_delete_64;
            this.btndelete.Location = new System.Drawing.Point(834, 488);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(99, 94);
            this.btndelete.TabIndex = 28;
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.Transparent;
            this.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnupdate.ForeColor = System.Drawing.Color.Transparent;
            this.btnupdate.Image = global::Student_Management_System.Properties.Resources.icons8_update_48;
            this.btnupdate.Location = new System.Drawing.Point(677, 488);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(77, 94);
            this.btnupdate.TabIndex = 27;
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.cboxDuration);
            this.groupBox1.Controls.Add(this.lblDuration);
            this.groupBox1.Controls.Add(this.cboxLevel);
            this.groupBox1.Controls.Add(this.lblLevel);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cboxCourse);
            this.groupBox1.Controls.Add(this.lblCourse);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(605, 60);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(567, 268);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Course Details";
            // 
            // cboxDuration
            // 
            this.cboxDuration.DisplayMember = "Duration";
            this.cboxDuration.FormattingEnabled = true;
            this.cboxDuration.Items.AddRange(new object[] {
            "06 months",
            "01 year",
            "02 years",
            "04 years"});
            this.cboxDuration.Location = new System.Drawing.Point(199, 189);
            this.cboxDuration.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboxDuration.Name = "cboxDuration";
            this.cboxDuration.Size = new System.Drawing.Size(277, 28);
            this.cboxDuration.TabIndex = 6;
            this.cboxDuration.ValueMember = "Duration";
            this.cboxDuration.SelectedIndexChanged += new System.EventHandler(this.cboxDuration_SelectedIndexChanged);
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(37, 189);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(140, 20);
            this.lblDuration.TabIndex = 5;
            this.lblDuration.Text = "Course Duration";
            // 
            // cboxLevel
            // 
            this.cboxLevel.DisplayMember = "CLevel";
            this.cboxLevel.FormattingEnabled = true;
            this.cboxLevel.Items.AddRange(new object[] {
            "Certificate",
            "Diploma",
            "Higher National Diploma",
            "Degree"});
            this.cboxLevel.Location = new System.Drawing.Point(199, 119);
            this.cboxLevel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboxLevel.Name = "cboxLevel";
            this.cboxLevel.Size = new System.Drawing.Size(277, 28);
            this.cboxLevel.TabIndex = 4;
            this.cboxLevel.ValueMember = "CLevel";
            this.cboxLevel.SelectedIndexChanged += new System.EventHandler(this.cboxLevel_SelectedIndexChanged);
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(37, 122);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(51, 20);
            this.lblLevel.TabIndex = 3;
            this.lblLevel.Text = "Level";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(37, 148);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 20);
            this.label5.TabIndex = 2;
            // 
            // cboxCourse
            // 
            this.cboxCourse.DisplayMember = "CourseName";
            this.cboxCourse.FormattingEnabled = true;
            this.cboxCourse.Items.AddRange(new object[] {
            "Agriculture",
            "Engineering",
            "English",
            "Information Technology",
            "Management",
            "Tourism and Hotel Management"});
            this.cboxCourse.Location = new System.Drawing.Point(199, 48);
            this.cboxCourse.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboxCourse.Name = "cboxCourse";
            this.cboxCourse.Size = new System.Drawing.Size(277, 28);
            this.cboxCourse.TabIndex = 1;
            this.cboxCourse.ValueMember = "CourseName";
            this.cboxCourse.SelectedIndexChanged += new System.EventHandler(this.cboxCourse_SelectedIndexChanged);
            // 
            // lblCourse
            // 
            this.lblCourse.AutoSize = true;
            this.lblCourse.Location = new System.Drawing.Point(37, 51);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(142, 20);
            this.lblCourse.TabIndex = 0;
            this.lblCourse.Text = "Selected Course";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.txtsub3);
            this.groupBox3.Controls.Add(this.txtsub2);
            this.groupBox3.Controls.Add(this.txtsub1);
            this.groupBox3.Controls.Add(this.txtMaths);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.cboxStream);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.txtresult3);
            this.groupBox3.Controls.Add(this.txtresult2);
            this.groupBox3.Controls.Add(this.txtresult1);
            this.groupBox3.Controls.Add(this.txtyear);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Controls.Add(this.txtEng);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.txtIndex);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Location = new System.Drawing.Point(31, 60);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox3.Size = new System.Drawing.Size(536, 522);
            this.groupBox3.TabIndex = 25;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Result";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(303, 477);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(18, 20);
            this.label7.TabIndex = 29;
            this.label7.Text = "3";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(303, 433);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(18, 20);
            this.label8.TabIndex = 28;
            this.label8.Text = "2";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(303, 390);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(22, 20);
            this.label9.TabIndex = 27;
            this.label9.Text = "1 ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(27, 478);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(18, 20);
            this.label6.TabIndex = 26;
            this.label6.Text = "3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 434);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(18, 20);
            this.label4.TabIndex = 25;
            this.label4.Text = "2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 391);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(22, 20);
            this.label3.TabIndex = 24;
            this.label3.Text = "1 ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(388, 353);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 20);
            this.label2.TabIndex = 23;
            this.label2.Text = "Results";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(88, 353);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 20);
            this.label1.TabIndex = 22;
            this.label1.Text = "Subjects";
            // 
            // txtsub3
            // 
            this.txtsub3.Location = new System.Drawing.Point(54, 475);
            this.txtsub3.Name = "txtsub3";
            this.txtsub3.Size = new System.Drawing.Size(174, 26);
            this.txtsub3.TabIndex = 21;
            // 
            // txtsub2
            // 
            this.txtsub2.Location = new System.Drawing.Point(54, 428);
            this.txtsub2.Name = "txtsub2";
            this.txtsub2.Size = new System.Drawing.Size(174, 26);
            this.txtsub2.TabIndex = 20;
            // 
            // txtsub1
            // 
            this.txtsub1.Location = new System.Drawing.Point(54, 387);
            this.txtsub1.Name = "txtsub1";
            this.txtsub1.Size = new System.Drawing.Size(174, 26);
            this.txtsub1.TabIndex = 19;
            // 
            // txtMaths
            // 
            this.txtMaths.Location = new System.Drawing.Point(175, 177);
            this.txtMaths.Name = "txtMaths";
            this.txtMaths.Size = new System.Drawing.Size(227, 26);
            this.txtMaths.TabIndex = 18;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(33, 177);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(53, 20);
            this.label12.TabIndex = 17;
            this.label12.Text = "Maths";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(33, 127);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(61, 20);
            this.label13.TabIndex = 16;
            this.label13.Text = "English";
            // 
            // cboxStream
            // 
            this.cboxStream.FormattingEnabled = true;
            this.cboxStream.Items.AddRange(new object[] {
            "Arts",
            "Bio-science",
            "Commerce",
            "Maths",
            "Technology"});
            this.cboxStream.Location = new System.Drawing.Point(175, 305);
            this.cboxStream.Name = "cboxStream";
            this.cboxStream.Size = new System.Drawing.Size(227, 28);
            this.cboxStream.TabIndex = 15;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(33, 308);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(61, 20);
            this.label14.TabIndex = 14;
            this.label14.Text = "Stream";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(107, 227);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(33, 20);
            this.label15.TabIndex = 13;
            this.label15.Text = "A/L";
            // 
            // txtresult3
            // 
            this.txtresult3.Location = new System.Drawing.Point(329, 475);
            this.txtresult3.Name = "txtresult3";
            this.txtresult3.Size = new System.Drawing.Size(174, 26);
            this.txtresult3.TabIndex = 12;
            // 
            // txtresult2
            // 
            this.txtresult2.Location = new System.Drawing.Point(329, 428);
            this.txtresult2.Name = "txtresult2";
            this.txtresult2.Size = new System.Drawing.Size(174, 26);
            this.txtresult2.TabIndex = 10;
            // 
            // txtresult1
            // 
            this.txtresult1.Location = new System.Drawing.Point(329, 387);
            this.txtresult1.Name = "txtresult1";
            this.txtresult1.Size = new System.Drawing.Size(174, 26);
            this.txtresult1.TabIndex = 8;
            // 
            // txtyear
            // 
            this.txtyear.Location = new System.Drawing.Point(175, 259);
            this.txtyear.Name = "txtyear";
            this.txtyear.Size = new System.Drawing.Size(227, 26);
            this.txtyear.TabIndex = 6;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(33, 262);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(43, 20);
            this.label19.TabIndex = 5;
            this.label19.Text = "Year";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(120, 37);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(34, 20);
            this.label20.TabIndex = 4;
            this.label20.Text = "O/L";
            // 
            // txtEng
            // 
            this.txtEng.Location = new System.Drawing.Point(175, 127);
            this.txtEng.Name = "txtEng";
            this.txtEng.Size = new System.Drawing.Size(227, 26);
            this.txtEng.TabIndex = 3;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(33, 130);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(0, 20);
            this.label21.TabIndex = 2;
            // 
            // txtIndex
            // 
            this.txtIndex.Location = new System.Drawing.Point(175, 82);
            this.txtIndex.Name = "txtIndex";
            this.txtIndex.Size = new System.Drawing.Size(227, 26);
            this.txtIndex.TabIndex = 1;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(33, 85);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(48, 20);
            this.label22.TabIndex = 0;
            this.label22.Text = "Index";
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.BackColor = System.Drawing.Color.Transparent;
            this.lblRegNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNo.Location = new System.Drawing.Point(448, 22);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(122, 29);
            this.lblRegNo.TabIndex = 30;
            this.lblRegNo.Text = "Reg Num";
            // 
            // cmbregno
            // 
            this.cmbregno.DisplayMember = "RegNo";
            this.cmbregno.FormattingEnabled = true;
            this.cmbregno.Location = new System.Drawing.Point(576, 22);
            this.cmbregno.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbregno.Name = "cmbregno";
            this.cmbregno.Size = new System.Drawing.Size(178, 28);
            this.cmbregno.TabIndex = 29;
            this.cmbregno.SelectedIndexChanged += new System.EventHandler(this.cmbregno_SelectedIndexChanged);
            // 
            // btnmain
            // 
            this.btnmain.BackColor = System.Drawing.Color.Transparent;
            this.btnmain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmain.ForeColor = System.Drawing.Color.Transparent;
            this.btnmain.Image = global::Student_Management_System.Properties.Resources.icons8_top_menu_30;
            this.btnmain.Location = new System.Drawing.Point(1, -2);
            this.btnmain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnmain.Name = "btnmain";
            this.btnmain.Size = new System.Drawing.Size(63, 54);
            this.btnmain.TabIndex = 31;
            this.btnmain.UseVisualStyleBackColor = false;
            this.btnmain.Click += new System.EventHandler(this.btnmain_Click);
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Student_Management_System.Properties.Resources._9ff3020d_be04_41c1_acca_eafc10cab1dd;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1202, 642);
            this.Controls.Add(this.btnmain);
            this.Controls.Add(this.lblRegNo);
            this.Controls.Add(this.cmbregno);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "Form7";
            this.Text = "Form7";
            this.Load += new System.EventHandler(this.Form7_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cboxDuration;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.ComboBox cboxLevel;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboxCourse;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtsub3;
        private System.Windows.Forms.TextBox txtsub2;
        private System.Windows.Forms.TextBox txtsub1;
        private System.Windows.Forms.TextBox txtMaths;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cboxStream;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtresult3;
        private System.Windows.Forms.TextBox txtresult2;
        private System.Windows.Forms.TextBox txtresult1;
        private System.Windows.Forms.TextBox txtyear;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtEng;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtIndex;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.ComboBox cmbregno;
        private System.Windows.Forms.Button btnmain;
    }
}