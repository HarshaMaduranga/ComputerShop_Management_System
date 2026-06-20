using Computer_system;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace loginform
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProductReport pr = new ProductReport();
            pr.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CustomerReport pr = new CustomerReport();
            pr.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SalesReport pr = new SalesReport();
            pr.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
         
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void Reports_Load(object sender, EventArgs e)
        {

        }
    }
}
