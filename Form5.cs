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

namespace STUDENT_MANAGEMENT_SYSTEM_GRP5
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            Form2 dashBoardForm = new Form2();
            dashBoardForm.Show();
            this.Hide();//
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=dell\SQLEXPRESS;Initial Catalog=student_DB;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into lecturers values (@Lecturer_ID,@Lecturer_Name,@Lecturer_Contact_Number)", con);
            cmd.Parameters.AddWithValue("@Lecturer_ID",int.Parse (textBox1.Text));
            cmd.Parameters.AddWithValue("@Lecturer_Name", textBox2.Text);
            cmd.Parameters.AddWithValue("@Lecturer_Contact_Number", textBox3.Text);
            cmd.ExecuteNonQuery();

            con.Close();
            MessageBox.Show("Succesfully Added");

            SqlCommand cmd2 = new SqlCommand("Select * from lecturers", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=dell\SQLEXPRESS;Initial Catalog=student_DB;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Delete lecturers where Lecturer_ID=@Lecturer_ID", con);
            cmd.Parameters.AddWithValue("@Lecturer_ID", int.Parse(textBox1.Text));
            cmd.ExecuteNonQuery();

            con.Close();
            MessageBox.Show("Succesfully Deleted");

            SqlCommand cmd2 = new SqlCommand("Select * from lecturers", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
    }
}
