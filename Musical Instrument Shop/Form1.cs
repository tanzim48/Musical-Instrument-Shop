
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Musical_Instrument_Shop
{
    public partial class Form1 : Form
    {

        SqlConnection con = new SqlConnection(
            @"Data Source=localhost\SQLEXPRESS;
      Initial Catalog=Musical Shop Management;
      Integrated Security=True");


        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (UIdTb.Text.Trim() == "" || PassTb.Text == "")
            {
                MessageBox.Show("Please enter Admin Name and Password.");
                return;
            }

            try
            {
                string query = @"SELECT COUNT(*) FROM AdminTbl
                                 WHERE AdmName = @Name
                                 AND AdmPass = @Pass";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", UIdTb.Text.Trim());
                    cmd.Parameters.AddWithValue("@Pass", PassTb.Text);

                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Password Correct! Login Successful.");

                        Instruments instr = new Instruments();
                        instr.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Wrong Admin Name or Password.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Sells seller = new Sells();
            seller.Show();

            this.Hide();
        }
    }
}
