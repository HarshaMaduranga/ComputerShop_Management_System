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

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void sale_Load(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "SELECT * FROM product", con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                comboProductId.Items.Add(dr["ProductId"].ToString());
                comboProductName.Items.Add(dr["ProductName"].ToString());
            }

            con.Close();
        }


        private void button5_Click(object sender, EventArgs e)
        {
            Dashboard dashboard=new Dashboard();
            dashboard.Show();

            this.Hide();
        }

        private void btnSelect_Click(object sender, EventArgs e)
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

            con.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
 "INSERT INTO Customers(CustomerID,CustomerName,Telephone,Email) VALUES(@id,@name,@tel,@email)", con);

            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text);
            cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@tel", txtTel.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Customer Added.");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            int qty = Convert.ToInt32(txtQuantity.Text);
            decimal price = Convert.ToDecimal(txtPrice.Text);

            decimal totalPrice = qty * price;

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Sales(CustomerID, ProductId, BuyingQuantity, TotalPrice) VALUES(@cusid,@proid,@qua,@price)", con);

            cmd.Parameters.AddWithValue("@cusid", txtCustomerID.Text);
            cmd.Parameters.AddWithValue("@proid", comboProductId.Text);
            cmd.Parameters.AddWithValue("@qua", qty);
            cmd.Parameters.AddWithValue("@price", totalPrice);

            cmd.ExecuteNonQuery();

            // Reduce stock quantity
            SqlCommand updateQty = new SqlCommand(
            "UPDATE Product SET Quantiy = Quantiy - @qty WHERE ProductId=@proid", con);

            updateQty.Parameters.AddWithValue("@qty", qty);
            updateQty.Parameters.AddWithValue("@proid", comboProductId.Text);

            updateQty.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Product Added");

            dataGridView1.Rows.Add(
            comboProductId.Text,
            comboProductName.Text,
            price,
            qty,
            totalPrice);


            //clear textboxes
            comboProductId.Text = "";
            comboProductName.Text = "";
            txtPrice.Clear();
            txtQuantity.Clear();
            txtBaQa.Clear();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            comboProductId.Text = "";
            comboProductName.Text = "";
            txtPrice.Clear();
            txtQuantity.Clear();
            txtBaQa.Clear();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            con.Open();

            // Get quantity from Sales table
            SqlCommand getQty = new SqlCommand(
                "SELECT BuyingQuantity FROM Sales WHERE CustomerID=@cusid AND ProductId=@proid",
                con);

            getQty.Parameters.AddWithValue("@cusid", txtCustomerID.Text);
            getQty.Parameters.AddWithValue("@proid", comboProductId.Text);

            object result = getQty.ExecuteScalar();

            if (result != null)
            {
                int qty = Convert.ToInt32(result);

                // Delete from Sales table
                SqlCommand deleteSale = new SqlCommand(
                    "DELETE FROM Sales WHERE CustomerID=@cusid AND ProductId=@proid",
                    con);

                deleteSale.Parameters.AddWithValue("@cusid", txtCustomerID.Text);
                deleteSale.Parameters.AddWithValue("@proid", comboProductId.Text);

                deleteSale.ExecuteNonQuery();

                // Add quantity back to Product table
                SqlCommand updateProduct = new SqlCommand(
                    "UPDATE Product SET Quantiy = Quantiy + @qty WHERE ProductId=@proid",
                    con);

                updateProduct.Parameters.AddWithValue("@qty", qty);
                updateProduct.Parameters.AddWithValue("@proid", comboProductId.Text);

                updateProduct.ExecuteNonQuery();

                // Remove row from DataGridView
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells[0].Value != null &&
                        row.Cells[0].Value.ToString() == comboProductId.Text)
                    {
                        dataGridView1.Rows.Remove(row);
                        break;
                    }
                }

                MessageBox.Show("Sale Removed Successfully");

            }
            else
            {
                MessageBox.Show("Sale Record Not Found");
            }

            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            decimal subTotal = 0;

            // Calculate Grand Total from DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[4].Value != null)
                {
                    subTotal += Convert.ToDecimal(row.Cells[4].Value);
                }
            }

            con.Open();

            // Save subtotal to Customers table
            SqlCommand cmd = new SqlCommand(
            "UPDATE Customers SET SubTotal=@subtotal WHERE CustomerID=@cusid",
            con);

            cmd.Parameters.AddWithValue("@subtotal", subTotal);
            cmd.Parameters.AddWithValue("@cusid", txtCustomerID.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            // Open PaymentDetails Form
            Payment frm = new Payment();

            frm.txtSubTotal.Text = subTotal.ToString();
            frm.CustomerID = txtCustomerID.Text;

            frm.Show();


        }

        private void txtCustomerID_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Clear customer details
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtTel.Clear();
            txtEmail.Clear();

            // Clear product details
            comboProductId.Text = "";
            comboProductName.Text = "";
            txtPrice.Clear();
            txtQuantity.Clear();
            txtBaQa.Clear();

            // Clear DataGridView rows
            dataGridView1.Rows.Clear();

            MessageBox.Show("Sales form cleared.");
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
