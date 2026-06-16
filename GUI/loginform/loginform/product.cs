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

        private void LoadData()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Product", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Product VALUES(@id,@name,@price,@qty)", con);

            cmd.Parameters.AddWithValue("@id", txtProductID.Text);
            cmd.Parameters.AddWithValue("@name", txtProductName.Text);
            cmd.Parameters.AddWithValue("@price", txtPrice.Text);
            cmd.Parameters.AddWithValue("@qty", txtQuantity.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Product Added");

            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "SELECT * FROM product WHERE ProductId=@productId", con);

            cmd.Parameters.AddWithValue("@productId", txtProductID.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtProductName.Text = dr["ProductName"].ToString();
                txtPrice.Text = dr["Price"].ToString();
                txtQuantity.Text = dr["Quantiy"].ToString();
            }
            else
            {
                MessageBox.Show("Product Not Found");
            }

            con.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "UPDATE product SET ProductName=@productName, Price=@price, Quantiy=@quantity WHERE ProductId=@productId", con);

            cmd.Parameters.AddWithValue("@ProductId", txtProductID.Text);
            cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text);
            cmd.Parameters.AddWithValue("@Price", txtPrice.Text);
            cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Data Updated");

            LoadData();

            txtProductID.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Product WHERE ProductId=@productId", con);

            cmd.Parameters.AddWithValue("@productId", txtProductID.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Data Deleted");

            LoadData();

            txtProductID.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        private void product_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Dashboard dashboard= new Dashboard();
            dashboard.Show();

            this.Hide();
        }
    }
}
