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
    public partial class frmViewStu : Form
    {
        private string connectionString = "Data Source=DESKTOP-VA6IJTT;Initial Catalog=SMS;Integrated Security=True";

        public frmViewStu()
        {
            InitializeComponent();
            
        }

        SqlDataAdapter sqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-VA6IJTT;Initial Catalog=SMS;Integrated Security=True");

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmlogin fm = new frmlogin();
            fm.Show();
            this.Hide();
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbregno.SelectedValue != null)
            {
                string regNo = cmbregno.SelectedValue.ToString();

                string query = "UPDATE SREG SET " +
                               "FirstName = @FirstName, " +
                               "LastName = @LastName, " +
                               "DateOfBirth = @DateOfBirth, " +
                               "Gender = @Gender, " +
                               "NIC = @NIC, " +
                               "Address = @Address, " +
                               "Email = @Email, " +
                               "Mobile = @Mobile, " +
                               "FatherName = @FatherName, " +
                               "MotherName = @MotherName, " +
                               "Contact = @Contact " +
                               "WHERE RegNo = @RegNo";

                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@FirstName", txtfstname.Text);
                            cmd.Parameters.AddWithValue("@LastName", txtlstname.Text);
                            cmd.Parameters.AddWithValue("@DateOfBirth", dob.Value);
                            cmd.Parameters.AddWithValue("@Gender", rdbmale.Checked ? "Male" : rdbfemale.Checked ? "Female" : "Other");
                            cmd.Parameters.AddWithValue("@NIC", txtnic.Text);
                            cmd.Parameters.AddWithValue("@Address", txtaddress.Text);
                            cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                            cmd.Parameters.AddWithValue("@Mobile", txtmobile.Text);
                            cmd.Parameters.AddWithValue("@FatherName", txtfname.Text);
                            cmd.Parameters.AddWithValue("@MotherName", txtmname.Text);
                            cmd.Parameters.AddWithValue("@Contact", txtconno.Text);
                            cmd.Parameters.AddWithValue("@RegNo", regNo);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Student data updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("No data was updated. Please check the registration number and try again.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while updating student data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a registration number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }




        
        private void LoadRegNum()
        {
            string query = "SELECT RegNo FROM SREG";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cmbregno.DisplayMember = "RegNo";
                        cmbregno.ValueMember = "RegNo";
                        cmbregno.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading registration numbers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void LoadStudentData(string regNo)
        {
            string query = "SELECT * FROM SREG WHERE RegNo = @RegNo";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RegNo", regNo);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                
                                txtfstname.Text = reader["FirstName"].ToString();
                                txtlstname.Text = reader["LastName"].ToString();
                                dob.Value = Convert.ToDateTime(reader["DateOfBirth"]);

                                string gender = reader["Gender"].ToString();
                                if (gender == "Male") rdbmale.Checked = true;
                                else if (gender == "Female") rdbfemale.Checked = true;
                                else rdbother.Checked = true;

                                txtnic.Text = reader["NIC"].ToString();
                                txtaddress.Text = reader["Address"].ToString();
                                txtemail.Text = reader["Email"].ToString();
                                txtmobile.Text = reader["Mobile"].ToString();
                                txtfname.Text = reader["FatherName"].ToString();
                                txtmname.Text = reader["MotherName"].ToString();
                                txtconno.Text = reader["Contact"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student data: " + ex.Message);
            }
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cmbregno.SelectedValue != null)
            {
                string regNo = cmbregno.SelectedValue.ToString();

                
                DialogResult result = MessageBox.Show("Are you sure you want to delete this student?",
                                                      "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM SREG WHERE RegNo = @RegNo";

                    try
                    {
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            con.Open();
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@RegNo", regNo);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Student data deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    ClearForm(); 
                                    LoadRegNum(); 
                                }
                                else
                                {
                                    MessageBox.Show("No data was deleted. Please check the registration number and try again.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while deleting student data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a registration number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Form7 fm = new Form7();
            fm.Show();
            this.Hide();
        }

        private void linklblAddrecord_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRegStu fm = new frmRegStu();
            fm.Show();
            this.Hide();
        }

        private void cmbregno_SelectedIndexChanged_2(object sender, EventArgs e)
        {
            if (cmbregno.SelectedValue != null)
            {
                string query = "SELECT * FROM SREG WHERE RegNo = @RegNo";
                string selectedRegNo = cmbregno.SelectedValue.ToString();
                LoadStudentData(selectedRegNo);
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        using (SqlCommand command = new SqlCommand(query, con))
                        {
                            command.Parameters.AddWithValue("@RegNo", selectedRegNo);

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    txtfstname.Text = reader["FirstName"].ToString();
                                    txtlstname.Text = reader["LastName"].ToString();
                                    dob.Value = Convert.ToDateTime(reader["DateOfBirth"]);
                                    string gender = reader["Gender"].ToString();

                                    if (gender == "Male")
                                        rdbmale.Checked = true;
                                    else if (gender == "Female")
                                        rdbfemale.Checked = true;
                                    else
                                        rdbother.Checked = true;

                                    txtnic.Text = reader["NIC"].ToString();
                                    txtaddress.Text = reader["Address"].ToString();
                                    txtemail.Text = reader["Email"].ToString();
                                    txtmobile.Text = reader["Mobile"].ToString();
                                    txtfname.Text = reader["FatherName"].ToString();
                                    txtmname.Text = reader["MotherName"].ToString();
                                    txtconno.Text = reader["Contact"].ToString();
                                }
                                else
                                {
                                    MessageBox.Show("Selected registration number not found in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while accessing the database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void frmViewStu_Load_1(object sender, EventArgs e)
        {
            LoadRegNum();  
        }
    }
}

