using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Management_System
{
    public partial class frmlogin : Form
    {
        public frmlogin()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            String usn, pwd;
            usn = txtuname.Text;
            pwd = txtpword.Text;
            if (usn == "Admin" && pwd == "Skills@123")
            {
                frmmain fm = new frmmain();
                fm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Login Credentials,Please check Username and Password and try again.", "Invalid Login Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtpword.Clear();
                txtuname.Clear();
                txtuname.Focus();
            }
        }

        private void btnclr_Click(object sender, EventArgs e)
        {
            txtuname.Clear();
            txtpword.Clear();
            txtuname.Focus();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
