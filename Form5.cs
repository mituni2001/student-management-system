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
    public partial class Form5 : Form
    {
        private string connectionString = "Data Source=DESKTOP-VA6IJTT;Initial Catalog=SMS;Integrated Security=True";

        public Form5()
        {
            InitializeComponent();
        }

        SqlDataAdapter sqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-VA6IJTT;Initial Catalog=SMS;Integrated Security=True");

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cboxCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxCourse.SelectedIndex != -1)  
            {
                cboxLevel.Enabled = true;  
            }
        }

        private void cboxLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> durations = new List<string>();  

            cboxDuration.Enabled = true; 

            switch (cboxLevel.SelectedItem.ToString())
            {
                case "Certificate":
                    durations.Add("06 months");
                    break;
                case "Diploma":
                    durations.Add("01 year");
                    break;
                case "Higher National Diploma":
                    durations.Add("02 years");
                    break;
                case "Degree":
                    durations.Add("04 years");
                    break;
                default:
                    cboxDuration.Enabled = false;  
                    return;  
            }

            
            cboxDuration.DataSource = durations;

            if (cboxDuration.Items.Count > 0)
            {
                cboxDuration.SelectedIndex = 0;  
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

        private void buttonreg_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {

                    con.Open();
                    
                    SqlCommand cmd = new SqlCommand("INSERT INTO [CQDETAIL] (IndexNum, English, Maths, Year, Streams, Subject01, Subject02, Subject03, Result01, Result02, Result03, Course, Clevel, Duration) " +
                                                    "VALUES (@IndexNum, @English, @Maths, @Year, @Streams, @Subject01, @Subject02, @Subject03, @Result01, @Result02, @Result03, @Course, @Clevel, @Duration)", con);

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

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record Added Successfully", "Details Registered!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    Form5 fm = new Form5();
                    fm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while inserting data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            cboxStream.Items.AddRange(new string[] { "Select","Arts", "Science", "Commerce", "Maths", "Technology" });

            
            cboxCourse.Items.AddRange(new string[] {
       "Select", "Agriculture", "Engineering", "English", "Management", "Software Engineering", "Tourism and Hotel Management"
    });

            
            cboxLevel.Enabled = false;
            cboxDuration.Enabled = false;

        }

        private void lblRegNo_Click(object sender, EventArgs e)
        {

        }

        private void btnmain_Click(object sender, EventArgs e)
        {
            frmmain fm = new frmmain();
            fm.Show();
            this.Hide();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            frmRegStu fm = new frmRegStu();
            fm.Show();
            this.Hide();
        }
    }
}

