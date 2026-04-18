using StudentNamespace;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentInfoApplication
{
    public partial class frmStudentInfo : Form
    {
        public frmStudentInfo()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentInfo std = new StudentInfo(textBox1.Text, textBox2.Text, textBox3.Text);

            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please input all student information",
                    "Missing Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {

                listBox1.Items.Add(std.ID);
                listBox2.Items.Add(std.firstname);
                listBox3.Items.Add(std.lastname);
            }
        }
    }
}