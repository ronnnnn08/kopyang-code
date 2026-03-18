using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudentCRUD
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            LoadStudents();

            cmbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cmbSection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });

            cmbCourse.SelectedIndex = -1;
            cmbSection.SelectedIndex = -1;


        }
        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();
            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                string query = @"SELECT id, firstname, lastname, course, section, age 
                 FROM students 
                 WHERE firstname LIKE @search 
                 OR lastname LIKE @search 
                 OR course LIKE @search 
                 OR section LIKE @search";

                MySql.Data.MySqlClient.MySqlCommand cmd = new
                    MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new
                    MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                System.Data.DataTable table = new System.Data.DataTable();

                adapter.Fill(table);

                dvgStudents.DataSource = table;

                dvgStudents.Columns["id"].HeaderText = "Student ID";
                dvgStudents.Columns["firstname"].HeaderText = "First Name";
                dvgStudents.Columns["lastname"].HeaderText = "Last Name";
                dvgStudents.Columns["course"].HeaderText = "Course";
                dvgStudents.Columns["section"].HeaderText = "Section";
                dvgStudents.Columns["age"].HeaderText = "Age";

                adapter.Dispose();
                cmd.Dispose();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }

        }
        private void dvgStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgStudents.Rows[e.RowIndex];
                txtID.Text = row.Cells["id"].Value.ToString();
                txtFirstName.Text = row.Cells["firstname"].Value.ToString();
                txtLastName.Text = row.Cells["lastname"].Value.ToString();
                cmbCourse.SelectedItem = row.Cells["course"].Value.ToString();
                cmbSection.SelectedItem = row.Cells["section"].Value.ToString();
                txtAge.Text = row.Cells["age"].Value.ToString();
            }
        }



        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int ID;

            if (!int.TryParse(txtID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please select a student first.");
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?"
                , "Confirm Delete"
                , MessageBoxButtons.YesNo
                , MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = @"DELETE FROM students WHERE id = @id";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@id", ID);

                cmd.ExecuteNonQuery();

                cmd.Dispose();

                MessageBox.Show("Student Deleted Successfully!");
                txtID.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                txtAge.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;

                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
                LoadStudents();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string firstname = txtFirstName.Text.Trim();
            string lastname = txtLastName.Text.Trim();
            string course = cmbCourse.SelectedItem?.ToString();
            string section = cmbSection.SelectedItem?.ToString();
            int age;
            int ID;

            if (!int.TryParse(txtID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please Click Record To Update");
                return;
            }
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = @"UPDATE students 
                         SET firstname=@firstname, lastname=@lastname, course=@course, section=@section, age=@age 
                         WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", ID);
                cmd.Parameters.AddWithValue("@firstname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);

                cmd.ExecuteNonQuery();
                cmd.Dispose();

                MessageBox.Show("Record Updated Successfully.");

                txtID.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                txtAge.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;

                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadStudents();
        }
    }
}

       
