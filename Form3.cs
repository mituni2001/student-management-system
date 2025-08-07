using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Student_Management_System
{
    public partial class frmRegStu : Form
    {
        public frmRegStu()
        {
            InitializeComponent();
            ClearForm();
        }
        SqlDataAdapter sqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-VA6IJTT;Initial Catalog=SMS;Integrated Security=True");


        private void btnclr_Click_1(object sender, EventArgs e)
        {
            
            txtfstname.Clear();
            txtlstname.Clear();
            dob.Value = DateTime.Now;
            rdbmale.Checked = false;
            rdbfemale.Checked = false;
            rdbother.Checked = false;
            txtnic.Clear();
            txtaddress.Clear();
            txtemail.Clear();
            txtmobile.Clear();
            txtfname.Clear();
            txtmname.Clear();
            txtconno.Clear();
            txtfstname.Focus();
        }

        private void ClearForm()
        {
            txtfstname.Clear();
            txtlstname.Clear();
            dob.Value = DateTime.Now;
            rdbmale.Checked = false;
            rdbfemale.Checked = false;
            rdbother.Checked = false;
            txtnic.Clear();
            txtaddress.Clear();
            txtemail.Clear();
            txtmobile.Clear();
            txtfname.Clear();
            txtmname.Clear();
            txtconno.Clear();
            txtfstname.Focus();
            
        }

        private void btnreg_Click(object sender, EventArgs e)
        {
            try
            {
                String connectionString = "Data Source=DESKTOP-VA6IJTT;Initial Catalog=SMS;Integrated Security=True";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string gen = rdbmale.Checked ? "Male" : rdbfemale.Checked ? "Female" : "Other";
                    DateTime date = dob.Value;

                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO [SREG](FirstName, LastName, DateOfBirth, Gender, Nic, Address, Email, Mobile, FatherName, MotherName, Contact) " +
                        "VALUES (@FirstName, @LastName, @DateOfBirth, @Gender, @Nic, @Address, @Email, @Mobile, @FatherName, @MotherName, @Contact)", con);

                    cmd.Parameters.AddWithValue("@FirstName", txtfstname.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtlstname.Text);
                    cmd.Parameters.AddWithValue("@DateOfBirth", date);
                    cmd.Parameters.AddWithValue("@Gender", gen);
                    cmd.Parameters.AddWithValue("@Nic", txtnic.Text);
                    cmd.Parameters.AddWithValue("@Address", txtaddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                    cmd.Parameters.AddWithValue("@Mobile", txtmobile.Text);
                    cmd.Parameters.AddWithValue("@FatherName", txtfname.Text);
                    cmd.Parameters.AddWithValue("@MotherName", txtmname.Text);
                    cmd.Parameters.AddWithValue("@Contact", txtconno.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record Added Successfully", "Registered Student!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                }
                Form5 frm5 = new Form5();
                frm5.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while inserting data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
      

        private void linklblview_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form5 fm = new Form5();
            fm.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            frmlogin fm = new frmlogin();
            fm.Show();
            this.Hide();
        }

        private void btnmain_Click(object sender, EventArgs e)
        {
            frmmain fm = new frmmain();
            fm.Show();
            this.Hide();
        }
    }
}
