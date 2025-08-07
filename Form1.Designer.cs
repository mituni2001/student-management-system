namespace Student_Management_System
{
    partial class frmlogin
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
            this.gbox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbllogin = new System.Windows.Forms.Label();
            this.btnlogin = new System.Windows.Forms.Button();
            this.btnclr = new System.Windows.Forms.Button();
            this.txtpword = new System.Windows.Forms.TextBox();
            this.txtuname = new System.Windows.Forms.TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnlogout = new System.Windows.Forms.Button();
            this.gbox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbox1
            // 
            this.gbox1.BackColor = System.Drawing.Color.Transparent;
            this.gbox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.gbox1.Controls.Add(this.pictureBox1);
            this.gbox1.Controls.Add(this.lbllogin);
            this.gbox1.Controls.Add(this.btnlogin);
            this.gbox1.Controls.Add(this.btnclr);
            this.gbox1.Controls.Add(this.txtpword);
            this.gbox1.Controls.Add(this.txtuname);
            this.gbox1.Controls.Add(this.lbl2);
            this.gbox1.Controls.Add(this.lbl1);
            this.gbox1.ForeColor = System.Drawing.Color.Transparent;
            this.gbox1.Location = new System.Drawing.Point(96, 221);
            this.gbox1.Margin = new System.Windows.Forms.Padding(1);
            this.gbox1.Name = "gbox1";
            this.gbox1.Padding = new System.Windows.Forms.Padding(1);
            this.gbox1.Size = new System.Drawing.Size(587, 455);
            this.gbox1.TabIndex = 0;
            this.gbox1.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = global::Student_Management_System.Properties.Resources.icons8_login_64__1_;
            this.pictureBox1.Location = new System.Drawing.Point(189, 48);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(90, 86);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // lbllogin
            // 
            this.lbllogin.AutoSize = true;
            this.lbllogin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lbllogin.Font = new System.Drawing.Font("Microsoft YaHei", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllogin.ForeColor = System.Drawing.Color.Black;
            this.lbllogin.Location = new System.Drawing.Point(286, 52);
            this.lbllogin.Name = "lbllogin";
            this.lbllogin.Size = new System.Drawing.Size(163, 64);
            this.lbllogin.TabIndex = 6;
            this.lbllogin.Text = "Login";
            // 
            // btnlogin
            // 
            this.btnlogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnlogin.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnlogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogin.ForeColor = System.Drawing.Color.Transparent;
            this.btnlogin.Image = global::Student_Management_System.Properties.Resources.icons8_login_64;
            this.btnlogin.Location = new System.Drawing.Point(435, 372);
            this.btnlogin.Margin = new System.Windows.Forms.Padding(0);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(83, 80);
            this.btnlogin.TabIndex = 5;
            this.btnlogin.UseVisualStyleBackColor = true;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // btnclr
            // 
            this.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclr.ForeColor = System.Drawing.Color.Transparent;
            this.btnclr.Image = global::Student_Management_System.Properties.Resources.icons8_clear_48;
            this.btnclr.Location = new System.Drawing.Point(62, 372);
            this.btnclr.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnclr.Name = "btnclr";
            this.btnclr.Size = new System.Drawing.Size(74, 81);
            this.btnclr.TabIndex = 4;
            this.btnclr.UseVisualStyleBackColor = true;
            this.btnclr.Click += new System.EventHandler(this.btnclr_Click);
            // 
            // txtpword
            // 
            this.txtpword.BackColor = System.Drawing.Color.AliceBlue;
            this.txtpword.Location = new System.Drawing.Point(215, 276);
            this.txtpword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtpword.Name = "txtpword";
            this.txtpword.Size = new System.Drawing.Size(291, 26);
            this.txtpword.TabIndex = 3;
            // 
            // txtuname
            // 
            this.txtuname.BackColor = System.Drawing.Color.AliceBlue;
            this.txtuname.Location = new System.Drawing.Point(215, 188);
            this.txtuname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtuname.Name = "txtuname";
            this.txtuname.Size = new System.Drawing.Size(291, 26);
            this.txtuname.TabIndex = 2;
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.ForeColor = System.Drawing.Color.Black;
            this.lbl2.Location = new System.Drawing.Point(58, 278);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(78, 20);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "Password";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.ForeColor = System.Drawing.Color.Black;
            this.lbl1.Location = new System.Drawing.Point(58, 189);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(89, 20);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "User Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(38, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(723, 57);
            this.label1.TabIndex = 1;
            this.label1.Text = "Student Management System\r\n";
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.Transparent;
            this.btnlogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.ForeColor = System.Drawing.Color.Transparent;
            this.btnlogout.Image = global::Student_Management_System.Properties.Resources.icons8_logout_48;
            this.btnlogout.Location = new System.Drawing.Point(685, 706);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(91, 95);
            this.btnlogout.TabIndex = 2;
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // frmlogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Student_Management_System.Properties.Resources.images__2_1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(826, 829);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gbox1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmlogin";
            this.Text = "Login";
            this.gbox1.ResumeLayout(false);
            this.gbox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbox1;
        private System.Windows.Forms.TextBox txtpword;
        private System.Windows.Forms.TextBox txtuname;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.Button btnclr;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Label lbllogin;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

