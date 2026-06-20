using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace loginform
{
    public partial class sale : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ComputerShopManagementSystem;Integrated Security=True");

        public sale()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }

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

        // ─── FORM LOAD ────────────────────────────────────────────────────────────
        private void sale_Load(object sender, EventArgs e)
        {
            StyleGrid();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM product", con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    comboProductId.Items.Add(dr["ProductId"].ToString());
                    comboProductName.Items.Add(dr["ProductName"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Load Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ─── EXIT BUTTON ──────────────────────────────────────────────────────────
        private void button5_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        // ─── SELECT PRODUCT ───────────────────────────────────────────────────────
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(comboProductId.Text) &&
                string.IsNullOrWhiteSpace(comboProductName.Text))
            {
                MessageBox.Show("Please select a Product ID or Product Name first.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Product WHERE ProductId=@productId OR ProductName=@productName", con);

                cmd.Parameters.AddWithValue("@productId", comboProductId.Text);
                cmd.Parameters.AddWithValue("@productName", comboProductName.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    comboProductId.Text = dr["ProductId"].ToString();
                    comboProductName.Text = dr["ProductName"].ToString();
                    txtPrice.Text = dr["Price"].ToString();
                    txtBaQa.Text = dr["Quantiy"].ToString();
                }
                else
                {
                    MessageBox.Show("Product not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        // ─── ADD CUSTOMER ─────────────────────────────────────────────────────────
        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Customer ID and Customer Name are required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();

                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Customers WHERE CustomerID=@id", con);
                checkCmd.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim());

                int exists = (int)checkCmd.ExecuteScalar();
                if (exists > 0)
                {
                    MessageBox.Show("A customer with this ID already exists. Please use a different Customer ID.",
                        "Duplicate Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Customers(CustomerID, CustomerName, Telephone, Email) " +
                    "VALUES(@id, @name, @tel, @email)", con);

                cmd.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@tel", txtTel.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer Added Successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ─── ADD SALE (ADD PRODUCT TO GRID) ──────────────────────────────────────
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please enter a Customer ID.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(comboProductId.Text))
            {
                MessageBox.Show("Please select a Product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please enter a Buying Quantity.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Buying Quantity must be a positive whole number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Invalid price. Please select a valid product first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (int.TryParse(txtBaQa.Text, out int stock) && qty > stock)
            {
                MessageBox.Show($"Not enough stock. Available quantity: {stock}", "Stock Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalPrice = qty * price;

            try
            {
                con.Open();

                SqlCommand checkCustomer = new SqlCommand(
                    "SELECT COUNT(*) FROM Customers WHERE CustomerID=@cusid", con);
                checkCustomer.Parameters.AddWithValue("@cusid", txtCustomerID.Text.Trim());

                int customerExists = (int)checkCustomer.ExecuteScalar();
                if (customerExists == 0)
                {
                    MessageBox.Show("Customer ID not found. Please add the customer first.",
                        "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Sales(CustomerID, ProductId, BuyingQuantity, TotalPrice) " +
                    "VALUES(@cusid, @proid, @qua, @price)", con);

                cmd.Parameters.AddWithValue("@cusid", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@proid", comboProductId.Text);
                cmd.Parameters.AddWithValue("@qua", qty);
                cmd.Parameters.AddWithValue("@price", totalPrice);

                cmd.ExecuteNonQuery();

                SqlCommand updateQty = new SqlCommand(
                    "UPDATE Product SET Quantiy = Quantiy - @qty WHERE ProductId=@proid", con);

                updateQty.Parameters.AddWithValue("@qty", qty);
                updateQty.Parameters.AddWithValue("@proid", comboProductId.Text);

                updateQty.ExecuteNonQuery();

                dataGridView1.Rows.Add(
                    comboProductId.Text,
                    comboProductName.Text,
                    price,
                    qty,
                    totalPrice);

                MessageBox.Show("Product Added to Sale.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                comboProductId.Text = "";
                comboProductName.Text = "";
                txtPrice.Clear();
                txtQuantity.Clear();
                txtBaQa.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding sale: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void label8_Click(object sender, EventArgs e) { }

        // ─── CLEAR PRODUCT FIELDS ─────────────────────────────────────────────────
        private void button6_Click_1(object sender, EventArgs e)
        {
            comboProductId.Text = "";
            comboProductName.Text = "";
            txtPrice.Clear();
            txtQuantity.Clear();
            txtBaQa.Clear();
        }

        private void button7_Click(object sender, EventArgs e) { }

        // ─── REMOVE SALE ──────────────────────────────────────────────────────────
        private void button8_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text) ||
                string.IsNullOrWhiteSpace(comboProductId.Text))
            {
                MessageBox.Show("Please enter Customer ID and select a Product to remove.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();

                SqlCommand getQty = new SqlCommand(
                    "SELECT BuyingQuantity FROM Sales WHERE CustomerID=@cusid AND ProductId=@proid", con);

                getQty.Parameters.AddWithValue("@cusid", txtCustomerID.Text.Trim());
                getQty.Parameters.AddWithValue("@proid", comboProductId.Text);

                object result = getQty.ExecuteScalar();

                if (result != null)
                {
                    int qty = Convert.ToInt32(result);

                    SqlCommand deleteSale = new SqlCommand(
                        "DELETE FROM Sales WHERE CustomerID=@cusid AND ProductId=@proid", con);

                    deleteSale.Parameters.AddWithValue("@cusid", txtCustomerID.Text.Trim());
                    deleteSale.Parameters.AddWithValue("@proid", comboProductId.Text);
                    deleteSale.ExecuteNonQuery();

                    SqlCommand updateProduct = new SqlCommand(
                        "UPDATE Product SET Quantiy = Quantiy + @qty WHERE ProductId=@proid", con);

                    updateProduct.Parameters.AddWithValue("@qty", qty);
                    updateProduct.Parameters.AddWithValue("@proid", comboProductId.Text);
                    updateProduct.ExecuteNonQuery();

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells[0].Value != null &&
                            row.Cells[0].Value.ToString() == comboProductId.Text)
                        {
                            dataGridView1.Rows.Remove(row);
                            break;
                        }
                    }

                    MessageBox.Show("Sale Removed Successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Sale record not found for this Customer and Product.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing sale: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ─── PAY / CHECKOUT ───────────────────────────────────────────────────────
        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please enter a Customer ID before proceeding to payment.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No items in the sales list. Please add products first.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subTotal = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[4].Value != null)
                    subTotal += Convert.ToDecimal(row.Cells[4].Value);
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Customers SET SubTotal=@subtotal WHERE CustomerID=@cusid", con);

                cmd.Parameters.AddWithValue("@subtotal", subTotal);
                cmd.Parameters.AddWithValue("@cusid", txtCustomerID.Text.Trim());

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving subtotal: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            Payment frm = new Payment();
            frm.txtSubTotal.Text = subTotal.ToString();
            frm.CustomerID = txtCustomerID.Text;
            frm.Show();
        }

        private void txtCustomerID_TextChanged(object sender, EventArgs e) { }

        // ─── CLEAR ENTIRE FORM ────────────────────────────────────────────────────
        private void button2_Click(object sender, EventArgs e)
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtTel.Clear();
            txtEmail.Clear();

            comboProductId.Text = "";
            comboProductName.Text = "";
            txtPrice.Clear();
            txtQuantity.Clear();
            txtBaQa.Clear();

            dataGridView1.Rows.Clear();

            MessageBox.Show("Sales form cleared.", "Cleared",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}