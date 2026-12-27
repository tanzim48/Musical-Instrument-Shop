using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Musical_Instrument_Shop
{
    public partial class Instruments : Form
    {
        public Instruments()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void Instruments_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = InstrumentDGV.Rows[e.RowIndex];

            InstKey = Convert.ToInt32(row.Cells["InstId"].Value);

            InstNameTb.Text = row.Cells["InstName"].Value.ToString();
            InstBrandCb.Text = row.Cells["InstBrand"].Value.ToString();
            InstQtyTb.Text = row.Cells["InstQty"].Value.ToString();
            InstPriceTb.Text = row.Cells["InstPrice"].Value.ToString();
            InstCatCb.Text = row.Cells["InstCat"].Value.ToString();
        }





        SqlConnection con = new SqlConnection(
            @"Data Source=localhost\SQLEXPRESS;
      Initial Catalog=Musical Shop Management;
      Integrated Security=True");



        private void button1_Click(object sender, EventArgs e)
        {
            if (InstNameTb.Text == "" ||
                InstQtyTb.Text == "" ||
                InstPriceTb.Text == "" ||
                InstBrandCb.SelectedIndex == -1 ||
                InstCatCb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
                return;
            }

            if (!int.TryParse(InstQtyTb.Text, out int qty) ||
                !decimal.TryParse(InstPriceTb.Text, out decimal price))
            {
                MessageBox.Show("Enter valid quantity and price.");
                return;
            }

            try
            {
                string query = @"INSERT INTO InstrumentTbl
        (InstName, InstBrand, InstQty, InstPrice, InstCat)
        VALUES (@Name, @Brand, @Qty, @Price, @Cat)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", InstNameTb.Text);
                    cmd.Parameters.AddWithValue("@Brand", InstBrandCb.Text);
                    cmd.Parameters.AddWithValue("@Qty", qty);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Cat", InstCatCb.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Instrument Added");
                populate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (InstKey <= 0)
            {
                MessageBox.Show("Select an instrument first.");
                return;
            }

            if (InstNameTb.Text == "" ||
                InstQtyTb.Text == "" ||
                InstPriceTb.Text == "" ||
                InstBrandCb.SelectedIndex == -1 ||
                InstCatCb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
                return;
            }

            if (!int.TryParse(InstQtyTb.Text, out int qty) ||
                !decimal.TryParse(InstPriceTb.Text, out decimal price))
            {
                MessageBox.Show("Enter valid quantity and price.");
                return;
            }

            try
            {
                string query = @"UPDATE InstrumentTbl SET
        InstName=@Name,
        InstBrand=@Brand,
        InstQty=@Qty,
        InstPrice=@Price,
        InstCat=@Cat
        WHERE InstId=@Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", InstNameTb.Text);
                    cmd.Parameters.AddWithValue("@Brand", InstBrandCb.Text);
                    cmd.Parameters.AddWithValue("@Qty", qty);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Cat", InstCatCb.Text);
                    cmd.Parameters.AddWithValue("@Id", InstKey);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Instrument Updated");
                populate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        int InstKey;



        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewPassTb.Text))
            {
                MessageBox.Show("Please enter a new password.");
                return;
            }

            try
            {
                string query = @"UPDATE TOP (1) AdminTbl
                         SET AdmPass = @Pass";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Pass", SqlDbType.NVarChar, 100).Value =
                        NewPassTb.Text;

                    con.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Password Updated Successfully!");
                        NewPassTb.Clear();
                    }
                    else
                    {
                        MessageBox.Show("No admin account found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Password Update Error: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }




        private void button3_Click(object sender, EventArgs e)
        {
            if (InstrumentDGV.CurrentRow == null ||
                InstrumentDGV.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select an instrument to delete.");
                return;
            }

            int id = Convert.ToInt32(
                InstrumentDGV.CurrentRow.Cells["InstId"].Value
            );

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this instrument?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            try
            {
                string query = "DELETE FROM InstrumentTbl WHERE InstId=@Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Instrument Deleted Successfully!");
                    else
                        MessageBox.Show("Instrument not found.");
                }

                InstKey = 0;
                populate();

                InstNameTb.Clear();
                InstBrandCb.SelectedIndex = -1;
                InstQtyTb.Clear();
                InstPriceTb.Clear();
                InstCatCb.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }


        public void populate()
        {
            try
            {
                string query = @"SELECT InstId, InstName, InstBrand,
                         InstQty, InstPrice, InstCat
                         FROM InstrumentTbl";

                SqlDataAdapter sda = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                sda.Fill(dt);

                InstrumentDGV.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void filter()
        {
            if (BrandSearchCb.SelectedIndex == -1)
                return;

            try
            {
                string query = @"SELECT InstId, InstName, InstBrand,
                         InstQty, InstPrice, InstCat
                         FROM InstrumentTbl
                         WHERE InstBrand=@Brand";

                SqlDataAdapter sda = new SqlDataAdapter(query, con);

                sda.SelectCommand.Parameters.AddWithValue(
                    "@Brand", BrandSearchCb.Text);

                DataTable dt = new DataTable();
                sda.Fill(dt);

                InstrumentDGV.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            populate();
        }




        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            filter();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }
    }

}
    



    

