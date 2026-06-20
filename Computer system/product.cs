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

namespace loginform
{
    public partial class product : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ComputerShopManagementSystem;Integrated Security=True");

        public product()
        {
            InitializeComponent();
            LoadData();
        }

        // ─── FORM LOAD ────────────────────────────────────────────────────────────
        private void product_Load(object sender, EventArgs e)
        {
            StyleGrid();
        }

        // ─── DATAGRIDVIEW STYLING ─────────────────────────────────────────────────
        private void StyleGrid()
        {
            // Overall grid
            dataGridView1.BackgroundColor = Color.FromArgb(10, 50, 100);
            dataGridView1.GridColor = Color.FromArgb(0, 100, 180);
            dataGridView1.BorderStyle = BorderStyle.None;

            // Column headers
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 70, 140);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 70, 140);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.ColumnHeadersHeight = 36;
            dataGridView1.EnableHeadersVisualStyles = false;

            // Row cells
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(15, 60, 120);
            dataGridView1.DefaultCellStyle.ForeColor = Color.White;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            // Alternating row (zebra stripe)
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(10, 45, 90);
            dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            // Row sizing and misc
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ─── LOAD DATA INTO GRID ──────────────────────────────────────────────────
        private void LoadData()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Product", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Load Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── CLEAR FIELDS ─────────────────────────────────────────────────────────
        private void ClearFields()
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        // ─── VALIDATE INPUTS ──────────────────────────────────────────────────────
        private bool ValidateInputs(bool requireAll = true)
        {
            if (string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                MessageBox.Show("Product ID is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductID.Focus();
                return false;
            }

            if (!requireAll) return true;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product Name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Price must be a valid positive number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Quantity must be a valid positive whole number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            return true;
        }

        // ─── ADD PRODUCT ──────────────────────────────────────────────────────────
        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                con.Open();

                // Check for duplicate Product ID
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Product WHERE ProductId=@id", con);
                checkCmd.Parameters.AddWithValue("@id", txtProductID.Text.Trim());

                int exists = (int)checkCmd.ExecuteScalar();
                if (exists > 0)
                {
                    MessageBox.Show("A product with this ID already exists. Please use a different Product ID.",
                        "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Product VALUES(@id, @name, @price, @qty)", con);

                cmd.Parameters.AddWithValue("@id", txtProductID.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Product Added Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ─── SELECT PRODUCT ───────────────────────────────────────────────────────
        private void button2_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(requireAll: false)) return;

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Product WHERE ProductId=@productId", con);
                cmd.Parameters.AddWithValue("@productId", txtProductID.Text.Trim());

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtProductName.Text = dr["ProductName"].ToString();
                    txtPrice.Text = dr["Price"].ToString();
                    txtQuantity.Text = dr["Quantiy"].ToString();
                }
                else
                {
                    MessageBox.Show("Product not found. Please check the Product ID.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ─── CLICK ROW TO FILL FIELDS ─────────────────────────────────────────────
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtProductID.Text = row.Cells["ProductId"].Value?.ToString();
                txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
                txtPrice.Text = row.Cells["Price"].Value?.ToString();
                txtQuantity.Text = row.Cells["Quantiy"].Value?.ToString();
            }
        }

        // ─── UPDATE PRODUCT ───────────────────────────────────────────────────────
        private void button3_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                con.Open();

                // Check product exists before updating
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Product WHERE ProductId=@id", con);
                checkCmd.Parameters.AddWithValue("@id", txtProductID.Text.Trim());

                int exists = (int)checkCmd.ExecuteScalar();
                if (exists == 0)
                {
                    MessageBox.Show("Product not found. Please select an existing product first.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Product SET ProductName=@productName, Price=@price, Quantiy=@quantity " +
                    "WHERE ProductId=@productId", con);

                cmd.Parameters.AddWithValue("@productId", txtProductID.Text.Trim());
                cmd.Parameters.AddWithValue("@productName", txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@quantity", int.Parse(txtQuantity.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Product Updated Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ─── DELETE PRODUCT ───────────────────────────────────────────────────────
        private void button4_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(requireAll: false)) return;

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete Product ID: {txtProductID.Text.Trim()}?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                con.Open();

                // Check product exists before deleting
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Product WHERE ProductId=@id", con);
                checkCmd.Parameters.AddWithValue("@id", txtProductID.Text.Trim());

                int exists = (int)checkCmd.ExecuteScalar();
                if (exists == 0)
                {
                    MessageBox.Show("Product not found. Please check the Product ID.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Product WHERE ProductId=@productId", con);
                cmd.Parameters.AddWithValue("@productId", txtProductID.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Product Deleted Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Cannot delete this product because it is referenced in existing sales records.",
                    "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ─── CLEAR BUTTON ─────────────────────────────────────────────────────────
        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // ─── EXIT BUTTON ──────────────────────────────────────────────────────────
        private void button5_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}