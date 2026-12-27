
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Musical_Instrument_Shop
{
    public partial class Sells : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=localhost\SQLEXPRESS;
              Initial Catalog=Musical Shop Management;
              Integrated Security=True");

        public Sells()
        {
            InitializeComponent();

            InstrumentDGV.CellClick += InstrumentDGV_CellClick;
            SearchCb.SelectedIndexChanged += SearchCb_SelectedIndexChanged;

            InstrumentDGV.ReadOnly = true;
            InstrumentDGV.AllowUserToAddRows = false;
            InstrumentDGV.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            InstrumentDGV.MultiSelect = false;

            BillDGV.ReadOnly = true;
            BillDGV.AllowUserToAddRows = false;
            BillDGV.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            BillDGV.MultiSelect = false;

            populate();
            LoadBrands();
        }

        // DISPLAY INSTRUMENTS
        public void populate()
        {
            try
            {
                string query = @"
                    SELECT InstId, InstName, InstPrice, InstQty
                    FROM dbo.InstrumentTbl";

                SqlDataAdapter sda = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                sda.Fill(dt);

                InstrumentDGV.DataSource = dt;

                InstrumentDGV.Columns["InstId"].Visible = false;
                InstrumentDGV.Columns["InstQty"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // LOAD BRAND FILTER
        private void LoadBrands()
        {
            try
            {
                SearchCb.Items.Clear();
                SearchCb.Items.Add("All Brands");

                string query = @"
                    SELECT DISTINCT InstBrand
                    FROM dbo.InstrumentTbl";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                            {
                                SearchCb.Items.Add(
                                    reader["InstBrand"].ToString());
                            }
                        }
                    }
                }

                SearchCb.SelectedIndex = 0;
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

        // FILTER BY BRAND
        public void filter()
        {
            try
            {
                string query;

                if (SearchCb.SelectedIndex <= 0)
                {
                    query = @"
                        SELECT InstId, InstName, InstPrice, InstQty
                        FROM dbo.InstrumentTbl";
                }
                else
                {
                    query = @"
                        SELECT InstId, InstName, InstPrice, InstQty
                        FROM dbo.InstrumentTbl
                        WHERE InstBrand = @Brand";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (SearchCb.SelectedIndex > 0)
                    {
                        cmd.Parameters.AddWithValue(
                            "@Brand", SearchCb.Text);
                    }

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    InstrumentDGV.DataSource = dt;

                    InstrumentDGV.Columns["InstId"].Visible = false;
                    InstrumentDGV.Columns["InstQty"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SearchCb_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            filter();
        }

        // SELECT INSTRUMENT
        private void InstrumentDGV_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = InstrumentDGV.Rows[e.RowIndex];

            InstNameTb.Text =
                row.Cells["InstName"].Value.ToString();

            InstPriceTb.Text =
                row.Cells["InstPrice"].Value.ToString();

            InstQtyTb.Clear();
        }

        // ADD AND SAVE SALE
        private void button1_Click(object sender, EventArgs e)
        {
            if (InstrumentDGV.CurrentRow == null ||
                string.IsNullOrWhiteSpace(InstNameTb.Text) ||
                string.IsNullOrWhiteSpace(InstQtyTb.Text))
            {
                MessageBox.Show(
                    "Please select an instrument and enter quantity.");
                return;
            }

            int quantity;

            if (!int.TryParse(InstQtyTb.Text, out quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Enter a valid quantity.");
                return;
            }

            int instId = Convert.ToInt32(
                InstrumentDGV.CurrentRow.Cells["InstId"].Value);

            int availableQty = Convert.ToInt32(
                InstrumentDGV.CurrentRow.Cells["InstQty"].Value);

            decimal price = Convert.ToDecimal(
                InstrumentDGV.CurrentRow.Cells["InstPrice"].Value);

            if (quantity > availableQty)
            {
                MessageBox.Show("Not enough stock available.");
                return;
            }

            decimal total = price * quantity;

            SqlTransaction transaction = null;

            try
            {
                con.Open();
                transaction = con.BeginTransaction();

                // UPDATE STOCK
                string stockQuery = @"
                    UPDATE dbo.InstrumentTbl
                    SET InstQty = InstQty - @Qty
                    WHERE InstId = @Id
                    AND InstQty >= @Qty";

                using (SqlCommand cmd = new SqlCommand(
                    stockQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Qty", quantity);
                    cmd.Parameters.AddWithValue("@Id", instId);

                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        throw new Exception(
                            "Insufficient stock available.");
                    }
                }

                // SAVE BILL
                string billQuery = @"
                    IF COLUMNPROPERTY(
                        OBJECT_ID('dbo.BillTbl'),
                        'BillId',
                        'IsIdentity'
                    ) = 1
                    BEGIN
                        INSERT INTO dbo.BillTbl
                        (BillAmt, BillDate)
                        VALUES (@Amount, GETDATE());
                    END
                    ELSE
                    BEGIN
                        DECLARE @NextId INT;

                        SELECT @NextId =
                            ISNULL(MAX(BillId), 0) + 1
                        FROM dbo.BillTbl WITH (UPDLOCK, HOLDLOCK);

                        INSERT INTO dbo.BillTbl
                        (BillId, BillAmt, BillDate)
                        VALUES
                        (@NextId, @Amount, GETDATE());
                    END";

                using (SqlCommand cmd = new SqlCommand(
                    billQuery, con, transaction))
                {
                    SqlParameter amount =
                        cmd.Parameters.Add(
                            "@Amount", SqlDbType.Decimal);

                    amount.Precision = 18;
                    amount.Scale = 2;
                    amount.Value = total;

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();

                // DISPLAY PURCHASED INSTRUMENT
                BillDGV.Rows.Add(
                    instId,
                    InstNameTb.Text,
                    price,
                    quantity,
                    total
                );

                MessageBox.Show(
                    "Sale Saved Successfully!\n\n" +
                    "Instrument: " + InstNameTb.Text +
                    "\nQuantity: " + quantity +
                    "\nTotal: " + total.ToString("0.00"));

                InstNameTb.Clear();
                InstQtyTb.Clear();
                InstPriceTb.Clear();

                populate();
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                    }
                }

                MessageBox.Show(
                    "Sale could not be saved: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                if (transaction != null)
                    transaction.Dispose();
            }
        }


        private void InstrumentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            InstrumentDGV_CellClick(sender, e);
        }

        // RESET
        private void button2_Click(object sender, EventArgs e)
        {
            BillDGV.Rows.Clear();

            InstNameTb.Clear();
            InstQtyTb.Clear();
            InstPriceTb.Clear();

            MessageBox.Show("Bill display cleared.");
        }

        // REFRESH
        private void button4_Click(object sender, EventArgs e)
        {
            populate();
            LoadBrands();

            InstNameTb.Clear();
            InstQtyTb.Clear();
            InstPriceTb.Clear();
        }

        // BACK
        private void button5_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BillDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
