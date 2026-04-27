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
    public partial class StudentOptions : Form
    {
        public StudentOptions()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var con = Configuration.getInstance().getConnection();
            string regNumber, name, dep, addr;
            int session = int.Parse(txtStSession.Text);
            regNumber = txtStRegNo.Text;
            name = txtStName.Text;
            dep = txtStDep.Text;
            addr = txtStAddr.Text;

            SqlCommand cmd = new SqlCommand("INSERT INTO Student (RegistrationNumber, Name, Department, Session, Address) VALUES (@RegistrationNumber, @Name, @Department, @Session, @Address)", con);
            cmd.Parameters.AddWithValue("@RegistrationNumber", regNumber);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Department", dep);
            cmd.Parameters.AddWithValue("@Session", session);
            cmd.Parameters.AddWithValue("@Address", addr);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Student Added Successfully...");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            showAllStudents();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (showSts.SelectedRows.Count > 0)
            {
                var con = Configuration.getInstance().getConnection();
                DataGridViewRow selectedRow = showSts.SelectedRows[0];
                string regNumber = selectedRow.Cells["RegistrationNumber"].Value.ToString();
                SqlCommand cmd = new SqlCommand("Update Student Set RegistrationNumber = @RegistrationNumber, Name = @Name, Department = @Department, Session = @Session, Address = @Address where (RegistrationNumber = @RegistrationNumber)", con);
                cmd.Parameters.AddWithValue("@RegistrationNumber", txtStRegNo.Text);
                cmd.Parameters.AddWithValue("@Name", txtStName.Text);
                cmd.Parameters.AddWithValue("@Department", txtStDep.Text);
                cmd.Parameters.AddWithValue("@Session", int.Parse(txtStSession.Text));
                cmd.Parameters.AddWithValue("@Address", txtStAddr.Text);
                cmd.ExecuteNonQuery();
                showAllStudents();
            }
            else
            {
                MessageBox.Show("you have to select one Row from Table...");
            }
        }

        private void showAllStudents()
        {
            var con = Configuration.getInstance().getConnection();
            SqlCommand cmd = new SqlCommand("Select * From Student", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            showSts.DataSource = dt;
        }
        private void showSts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (showSts.SelectedRows.Count > 0)
            {
                var con = Configuration.getInstance().getConnection();
                DataGridViewRow selectedRow = showSts.SelectedRows[0];
                string regNumber = selectedRow.Cells["RegistrationNumber"].Value.ToString();
                string Name = selectedRow.Cells["Name"].Value.ToString();
                string Dep = selectedRow.Cells["Department"].Value.ToString();
                string Session = selectedRow.Cells["Session"].Value.ToString();
                string Addr = selectedRow.Cells["Address"].Value.ToString();
                txtStRegNo.Text = regNumber;
                txtStName.Text = Name;
                txtStDep.Text = Dep;
                txtStSession.Text = Session;
                txtStAddr.Text = Addr;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (showSts.SelectedRows.Count > 0)
            {
                var con = Configuration.getInstance().getConnection();
                DataGridViewRow selectedRow = showSts.SelectedRows[0];
                string regNumber = selectedRow.Cells["RegistrationNumber"].Value.ToString();
                SqlCommand cmd = new SqlCommand("Delete From Student where RegistrationNumber = @RegistrationNumber", con);
                cmd.Parameters.AddWithValue("@RegistrationNumber", regNumber);
                cmd.ExecuteNonQuery();
                showAllStudents();
                if(showSts.Rows.Count == 0) {
                    txtStName.Text = "";
                    txtStAddr.Text = "";
                    txtStDep.Text = "";
                    txtStRegNo.Text = "";
                    txtStSession.Text = "";
                }

            }
            else
            {
                MessageBox.Show("you have to select one Row from Table...");
            }
        }
    }
}
