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
    public partial class Payment : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ComputerShopManagementSystem;Integrated Security=True");
        public Payment()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtDiscount.Text == "")
            {
                MessageBox.Show("Enter Discount Percentage");
                return;
            }

            decimal subtotal = Convert.ToDecimal(txtSubTotal.Text);

            decimal discountPercent = Convert.ToDecimal(txtDiscount.Text);

            decimal discountAmount =
                subtotal * discountPercent / 100;

            decimal grandTotal =
                subtotal - discountAmount;

            txtGrandTotal.Text = grandTotal.ToString("0.00");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtCashPaid.Text == "")
            {
                MessageBox.Show("Enter Cash Paid");
                return;
            }

            decimal grandTotal = Convert.ToDecimal(txtGrandTotal.Text);
            decimal cashPaid = Convert.ToDecimal(txtCashPaid.Text);

            if (cashPaid < grandTotal)
            {
                MessageBox.Show("Insufficient Cash");
                return;
            }

            decimal balance = cashPaid - grandTotal;

            txtBalance.Text = balance.ToString("0.00");
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        public string CustomerID;


        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();


            SqlCommand cmd = new SqlCommand(
            "UPDATE Customers SET Discount=@discount, GrandTotal=@grandtotal, SaleDate=@date, SaleTime=@time WHERE CustomerID=@cusid",
            con);

            cmd.Parameters.AddWithValue("@discount", txtDiscount.Text);
            cmd.Parameters.AddWithValue("@grandtotal", txtGrandTotal.Text);

            cmd.Parameters.AddWithValue("@date", DateTime.Now.Date);
            cmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("HH:mm:ss"));

            cmd.Parameters.AddWithValue("@cusid", CustomerID);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Payment Saved Successfully");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            sale sales=new sale();
            sales.Show();
            this.Hide();
        }

        private void Payment_Load(object sender, EventArgs e)
        {

        }
    }
}
