using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using task1Lab1.Forms;

namespace task1Lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStOp_Click(object sender, EventArgs e)
        {
            this.Hide();
            StudentOptions  stOptions = new StudentOptions();
            stOptions.Show();
        }

        private void btnCourOp_Click(object sender, EventArgs e)
        {
            this.Hide();
            CourseOp courseOP = new CourseOp();
            courseOP.Show();
        }
    }
}
