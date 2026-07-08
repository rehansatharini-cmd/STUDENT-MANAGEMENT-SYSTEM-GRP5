using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace STUDENT_MANAGEMENT_SYSTEM_GRP5
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=dell\SQLEXPRESS;Initial Catalog=student_DB;Integrated Security=True");
            con.Open();


            SqlCommand cmd = new SqlCommand ("INSERT INTO payments (Bill_ID, Date, Name, Amount, Reason) VALUES (@Bill_ID, @Date, @Name, @Amount, @Reason)",con);

                    
                        cmd.Parameters.AddWithValue("@Bill_ID", int.Parse(textBox1.Text));
                        cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@Name", comboBox1.Text);
                        cmd.Parameters.AddWithValue("@Amount", textBox2.Text);
                        cmd.Parameters.AddWithValue("@Reason", textBox3.Text);

                     
                        cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Successfully Saved");

                    
          

            PrintDocument doc = new PrintDocument();
            doc.PrintPage += new PrintPageEventHandler(Doc_PrintPage);

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = doc;

            
            preview.Width = 600;
            preview.Height = 800;

            preview.ShowDialog();
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            int y = 50;
            Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 14);

            e.Graphics.DrawString("------ BILL RECEIPT ------", titleFont, Brushes.Black, 50, y);
            y += 50;

            e.Graphics.DrawString("Bill ID: " + textBox1.Text, bodyFont, Brushes.Black, 50, y);
            y += 35;

            e.Graphics.DrawString("Date: " + dateTimePicker1.Value.ToString("yyyy-MM-dd"), bodyFont, Brushes.Black, 50, y);
            y += 35;

            e.Graphics.DrawString("Name: " + comboBox1.Text, bodyFont, Brushes.Black, 50, y);
            y += 35;

            e.Graphics.DrawString("Amount: " + textBox2.Text, bodyFont, Brushes.Black, 50, y);
            y += 35;

            e.Graphics.DrawString("Reason: " + textBox3.Text, bodyFont, Brushes.Black, 50, y);
            y += 45;

            e.Graphics.DrawString("---------------------------", titleFont, Brushes.Black, 50, y);
            y += 35;
            e.Graphics.DrawString("Thank You!", bodyFont, Brushes.Black, 80, y);
        }
        private void button7_Click(object sender, EventArgs e)
        {
            Form2 dashBoardForm = new Form2();
            dashBoardForm.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void Form6_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            try
            {
                string connectionString = @"Data Source=dell\SQLEXPRESS;Initial Catalog=student_DB;Integrated Security=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();


                    string query = "SELECT Name FROM student";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string studentName = reader["Name"].ToString();
                                comboBox1.Items.Add(studentName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }
        private void label2_Click(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}