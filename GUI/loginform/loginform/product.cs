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

        SqlConnection con = new SqlConnection(
        @"Data Source=(localdb)\MSSQLLocalDB;
        Initial Catalog=LibraryDB;
        Integrated Security=True");

        public product()
        {
            InitializeComponent();

            //LoadData();
        }

        /*void LoadData()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT productId, productName, price, quantity FROM product", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }*/

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO product(productId,productName,price,quantity) VALUES (@productId,@productName,@price,@quantity)", con);

            cmd.Parameters.AddWithValue("@productId", txtProid.Text);
            cmd.Parameters.AddWithValue("@productName", txtProName.Text);
            cmd.Parameters.AddWithValue("@price", texPrice.Text);
            cmd.Parameters.AddWithValue("@quantity", txtQuantity.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Data Saved");

            //LoadData();

            txtProid.Clear();
            txtProName.Clear();
            texPrice.Clear();
            txtQuantity.Clear();

            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "SELECT * FROM product WHERE productId=@productId", con);

            cmd.Parameters.AddWithValue("@productId", txtProid.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtProName.Text = dr["productName"].ToString();
                texPrice.Text = dr["price"].ToString();
                txtQuantity.Text = dr["quantity"].ToString();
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
            "UPDATE product SET productName=@productName, price=@price, quantity=@quantity WHERE productId=@productId", con);

            cmd.Parameters.AddWithValue("@productId", txtProid.Text);
            cmd.Parameters.AddWithValue("@productName", txtProName.Text);
            cmd.Parameters.AddWithValue("@price", texPrice.Text);
            cmd.Parameters.AddWithValue("@quantity", txtQuantity.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Data Updated");

            //LoadData();

            txtProid.Clear();
            txtProName.Clear();
            texPrice.Clear();
            txtQuantity.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM product WHERE productId=@productId", con);

            cmd.Parameters.AddWithValue("@productId", txtProid.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Data Deleted");

            //LoadData();

            txtProid.Clear();
            txtProName.Clear();
            texPrice.Clear();
            txtQuantity.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtProid.Clear();
            txtProName.Clear();
            texPrice.Clear();
            txtQuantity.Clear();
        }

        private void product_Load(object sender, EventArgs e)
        {

        }
    }
}
