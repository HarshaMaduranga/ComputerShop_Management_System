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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            product productForm = new product();
            productForm.Show();

            this.Hide();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            sale salesForm = new sale();
            salesForm.Show();

            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
        "Are you sure you want to logout?",
        "Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                login loginForm = new login();
                loginForm.Show();
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Reports report= new Reports();
            report.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
         "Computer Shop Management System\n\n" +
                "Our Computer Shop Management System is a streamlined digital platform " +
                "built to simplify retail operations, track inventory, and manage sales.\n\n" +
                "Developed By:\n" +
                "1. Harsha Maduranga\n" +
                "2. Sahan Maduranga\n" +
                "3. Kavindu Sadan\n" +
                "4. Senuri Chamodya\n" +
                "5. Tharushi Nethmini\n\n" +
                "© All rights reserved.",
                "About System",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
    );
        }
    }
}
