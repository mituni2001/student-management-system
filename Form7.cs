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
    public partial class Form7 : Form
    {
        private string connectionString = "Data Source=DESKTOP-VA6IJTT;Initial Catalog=SMS;Integrated Security=True";
        public Form7()
        {
            InitializeComponent();
        }

        SqlDataAdapter sqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-VA6IJTT;Initial Catalog=SMS;Integrated Security=True");

        private void cboxCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                cboxLevel.Enabled = true; 
                LoadLevelComboBox();
            }
        }

        private void cboxLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxLevel.SelectedValue != null && !string.IsNullOrEmpty(cboxLevel.SelectedValue.ToString()))
            {
                string selectedLevel = cboxLevel.SelectedValue.ToString();

                switch (selectedLevel)
                {
                    case "Certificate":
                        cboxDuration.SelectedItem = "06 months";
                        break;
                    case "Diploma":
                        cboxDuration.SelectedItem = "01 year";
                        break;
                    case "Higher National Diploma":
                        cboxDuration.SelectedItem = "02 years";
                        break;
                    case "Degree":
                        cboxDuration.SelectedItem = "04 years";
                        break;
                    default:
                        cboxDuration.SelectedItem = null; 
                        break;
                }
            }
        }

        private void cboxDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = "SELECT DISTINCT Duration FROM CQDETAIL";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);

                            cboxDuration.DisplayMember = "Duration";
                            cboxDuration.ValueMember = "Duration";
                            cboxDuration.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading durations: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCourseComboBox()
        {
            string query = "SELECT DISTINCT Course FROM CQDETAIL";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        
                        cboxCourse.DataSource = dt;

                        
                        cboxCourse.DisplayMember = "Course";
                        cboxCourse.ValueMember = "Course";

                        
                        cboxCourse.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading courses: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLevelComboBox()
        {
            string query = "SELECT DISTINCT CLevel FROM CQDETAIL";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        
                        cboxLevel.DataSource = dt;

                        
                        cboxLevel.DisplayMember = "CLevel";
                        cboxLevel.ValueMember = "CLevel";

                        
                        cboxLevel.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading levels: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (cmbregno.SelectedValue != null)
            {
                string CQID = cmbregno.SelectedValue.ToString();

                
                DialogResult result = MessageBox.Show("Are you sure you want to delete this student?",
                                                      "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM CQDETAIL WHERE CQID = @CQID";

                    try
                    {
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            con.Open();
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@CQID", CQID);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Student data deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (cmbregno.SelectedValue != null)
            {
                string CQID = cmbregno.SelectedValue.ToString();

                string query = "UPDATE CQDETAIL SET " +
                               "IndexNum = @IndexNum, " +
                               "English = @English, " +
                               "Maths = @Maths, " +
                               "Year = @Year, " +
                               "Streams = @Streams, " +
                               "Subject01 = @Subject01, " +
                               "Subject02 = @Subject02, " +
                               "Subject03 = @Subject03, " +
                               "Result01 = @Result01, " +
                               "Result02 = @Result02, " +
                               "Result03 = @Result03, " +
                               "Course = @Course, " +
                               "Clevel = @Clevel, " +
                               "Duration = @Duration " +
                               "WHERE CQID = @CQID";

                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@IndexNum", txtIndex.Text);
                            cmd.Parameters.AddWithValue("@English", txtEng.Text);
                            cmd.Parameters.AddWithValue("@Maths", txtMaths.Text);
                            cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                            cmd.Parameters.AddWithValue("@Streams", cboxStream.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Subject01", txtsub1.Text);
                            cmd.Parameters.AddWithValue("@Subject02", txtsub2.Text);
                            cmd.Parameters.AddWithValue("@Subject03", txtsub3.Text);
                            cmd.Parameters.AddWithValue("@Result01", txtresult1.Text);
                            cmd.Parameters.AddWithValue("@Result02", txtresult2.Text);
                            cmd.Parameters.AddWithValue("@Result03", txtresult3.Text);
                            cmd.Parameters.AddWithValue("@Course", cboxCourse.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Clevel", cboxLevel.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@Duration", cboxDuration.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@CQID", CQID);

                            
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Student data updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadRegistrationNumbers(); 
                                ClearForm();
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

        private void cmbregno_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                DataRowView drv = cmbregno.SelectedItem as DataRowView;
                if (drv != null)
                {
                    string selectedRegNo = drv["CQID"].ToString();
                    LoadStudentDetails(selectedRegNo);
                }
            }
        }

        private void LoadStudentDetails(string CQID)
        {
            string query = "SELECT * FROM CQDETAIL WHERE CQID = @CQID";
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@CQID", CQID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtIndex.Text = reader["IndexNum"].ToString();
                                txtEng.Text = reader["English"].ToString();
                                txtMaths.Text = reader["Maths"].ToString();
                                txtyear.Text = reader["Year"].ToString();
                                txtsub1.Text = reader["Subject01"].ToString();
                                txtsub2.Text = reader["Subject02"].ToString();
                                txtsub3.Text = reader["Subject03"].ToString();
                                txtresult1.Text = reader["Result01"].ToString();
                                txtresult2.Text = reader["Result02"].ToString();
                                txtresult3.Text = reader["Result03"].ToString();

                                
                                cboxStream.SelectedItem = reader["Streams"].ToString();
                                cboxCourse.SelectedItem = reader["Course"].ToString();
                                cboxLevel.SelectedItem = reader["CLevel"].ToString();
                                cboxDuration.SelectedItem = reader["Duration"].ToString();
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
        private void LoadStreamComboBox()
        {
            string query = "SELECT DISTINCT Streams FROM CQDETAIL"; 

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cboxStream.DisplayMember = "Streams"; 
                        cboxStream.ValueMember = "Streams";
                        cboxStream.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading streams: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnmain_Click(object sender, EventArgs e)
        {
            frmmain fm = new frmmain();
            fm.Show();
            this.Hide();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            LoadCourseComboBox();
            LoadLevelComboBox();
            LoadRegistrationNumbers();
            LoadStreamComboBox();
        }

        private void LoadRegistrationNumbers()
        {
            string query = "SELECT CQID FROM CQDETAIL"; 

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        
                        cmbregno.DataSource = dt;

                        
                        cmbregno.DisplayMember = "CQID";  
                        cmbregno.ValueMember = "CQID";    

                        
                        cmbregno.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading registration numbers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtIndex.Clear();
            txtEng.Clear();
            txtMaths.Clear();
            txtyear.Clear();
            txtsub1.Clear();
            txtsub2.Clear();
            txtsub3.Clear();
            txtresult1.Clear();
            txtresult2.Clear();
            txtresult3.Clear();
            cboxStream.SelectedIndex = 0;
            cboxCourse.SelectedIndex = 0;
            cboxLevel.SelectedIndex = 0;
            cboxDuration.SelectedIndex = 0;
        }
    }
}
