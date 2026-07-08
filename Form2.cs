using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STUDENT_MANAGEMENT_SYSTEM_GRP5
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 studentRegistrationForm = new Form3();
            studentRegistrationForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Form4 studentInformationForm = new Form4();
            studentInformationForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5 lecturerInformationForm = new Form5();
            lecturerInformationForm.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form6 paymentsForm = new Form6();
            paymentsForm.Show();
            this.Hide();
        }
    }
}
