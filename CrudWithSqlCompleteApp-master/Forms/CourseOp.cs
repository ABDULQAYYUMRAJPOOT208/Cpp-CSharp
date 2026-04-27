using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace task1Lab1.Forms
{
    public partial class CourseOp : Form
    {
        public CourseOp()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var config = Configuration.getInstance().getConnection();
            SqlCommand command = new SqlCommand("Insert into Course (Course_ID, Course_Name, Student_Name, Teacher_Name, Semester) Values (@Course_ID, @Course_Name, @Student_Name, @Teacher_Name, @Semester)", config);
            string id = textBox1.Text, name = textBox2.Text, stName = textBox3.Text, teacherName = textBox4.Text, semester = textBox5.Text;
            command.Parameters.AddWithValue("@Course_ID", id);
            command.Parameters.AddWithValue("@Course_Name", name);
            command.Parameters.AddWithValue("@Student_Name", stName);
            command.Parameters.AddWithValue("@Teacher_Name", teacherName);
            command.Parameters.AddWithValue("@Semester", semester);
            command.ExecuteNonQuery();
            showAllCourse();
        }
        private void showAllCourse()
        {
            var config = Configuration.getInstance().getConnection();
            SqlCommand command = new SqlCommand("Select * From Course", config);
            command.ExecuteNonQuery();
            SqlDataAdapter sqlData = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sqlData.Fill(dt);
            showCourse.DataSource = dt;
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            showAllCourse();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (showCourse.SelectedRows.Count > 0)
            {
                var con = Configuration.getInstance().getConnection();
                DataGridViewRow selectedRow = showCourse.SelectedRows[0];
                string regNumber = selectedRow.Cells["RegistrationNumber"].Value.ToString();
                SqlCommand cmd = new SqlCommand("Update Course Set Course_ID = @Course_ID, Course_Name = @Course_Name, Student_Name = @Student_Name, Teacher_Name = @Teacher_Name, Semester = @Semester where (Course_ID = @Course_ID)", con);
                cmd.Parameters.AddWithValue("@Course_ID", textBox1.Text);
                cmd.Parameters.AddWithValue("@Course_Name", textBox2.Text);
                cmd.Parameters.AddWithValue("@Student_Name", textBox3.Text);
                cmd.Parameters.AddWithValue("@Teacher_Name", textBox4.Text);
                cmd.Parameters.AddWithValue("@Semester", textBox5.Text);
                cmd.ExecuteNonQuery();
                showAllCourse();
            }
            else
            {
                MessageBox.Show("you have to select one Row from Table...");
            }
        }

        private void showCourse_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (showCourse.SelectedRows.Count > 0)
            {
                var con = Configuration.getInstance().getConnection();
                DataGridViewRow selectedRow = showCourse.SelectedRows[0];
                string id = selectedRow.Cells["Course_ID"].Value.ToString();
                string name = selectedRow.Cells["Course_Name"].Value.ToString();
                string stName = selectedRow.Cells["Student_Name"].Value.ToString();
                string teacherName = selectedRow.Cells["Teacher_Name"].Value.ToString();
                string sems = selectedRow.Cells["Semester"].Value.ToString();
                textBox1.Text = id;
                textBox2.Text = name;
                textBox3.Text = stName;
                textBox4.Text = teacherName;
                textBox5.Text = sems;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (showCourse.SelectedRows.Count > 0)
            {
                var config = Configuration.getInstance().getConnection();
                DataGridViewRow selectedRow = showCourse.SelectedRows[0];
                string id = selectedRow.Cells["Course_ID"].Value.ToString();
                SqlCommand command = new SqlCommand("Delete From Course where Course_ID = @Course_ID", config);
                command.Parameters.AddWithValue("@Course_ID", id);
                command.ExecuteNonQuery();
                showAllCourse();
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                
            }
            else
            {
                MessageBox.Show("you have to select one Row from Table...");
            }
        }
    }
}
