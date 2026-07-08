using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace STUDENT_MANAGEMENT_SYSTEM_GRP5
{
    public partial class Form3 : Form
    {


        public Form3()
        {
            InitializeComponent();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            Form2 dashBoardForm = new Form2();
            dashBoardForm.Show();
            this.Hide();//
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=dell\SQLEXPRESS;Initial Catalog=student_DB;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into student values (@StudentID,@Name,@NIC,@MobileNumber,@Address,@Email,@Subject) ", con);
            cmd.Parameters.AddWithValue("@StudentID", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@Name", textBox2.Text);
            cmd.Parameters.AddWithValue("@NIC", textBox3.Text);
            cmd.Parameters.AddWithValue("@MobileNumber", textBox4.Text);
            cmd.Parameters.AddWithValue("@Address", textBox5.Text);
            cmd.Parameters.AddWithValue("@Email", textBox6.Text);
            cmd.Parameters.AddWithValue("@Subject", textBox7.Text);
            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Student Details Saved Successfully");
        }


        private void button9_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=dell\SQLEXPRESS;Initial Catalog=student_DB;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Delete student where StudentID=@StudentID", con);
            cmd.Parameters.AddWithValue("@StudentID", int.Parse(textBox1.Text));
            cmd.ExecuteNonQuery();

            con.Close();
            MessageBox.Show("Succesfully Deleted");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=dell\SQLEXPRESS;Initial Catalog=student_DB;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Update student set Name=@Name,NIC=@NIC,phoneno=@phoneno,Address=@Address,Email=@Email,Subject=@Subject where StudentID=@StudentID ", con);

            cmd.Parameters.AddWithValue("@StudentID", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@Name", textBox2.Text);
            cmd.Parameters.AddWithValue("@NIC", textBox3.Text);
            cmd.Parameters.AddWithValue("@phoneno", textBox4.Text);
            cmd.Parameters.AddWithValue("@Address", textBox5.Text);
            cmd.Parameters.AddWithValue("@Email", textBox6.Text);
            cmd.Parameters.AddWithValue("@Subject", textBox7.Text);
            cmd.ExecuteNonQuery();

            con.Close();
            MessageBox.Show("Succesfully Updated");
        }
    }
}
