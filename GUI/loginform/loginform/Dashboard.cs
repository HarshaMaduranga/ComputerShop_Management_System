using System;
using System.Windows.Forms;

namespace loginform
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
        }

        // 1. SALES BUTTON CLICK
        private void btnSales_Click(object sender, EventArgs e)
        {
            sale salesForm = new sale();
            salesForm.Show();
            this.Hide();
        }

        // 2. PRODUCT BUTTON CLICK
        private void btnProducts_Click(object sender, EventArgs e)
        {
            product productForm = new product();
            productForm.Show();
            this.Hide();
        }

        // 3. ABOUT BUTTON CLICK
        private void button4_Click(object sender, EventArgs e)
        {
            string systemDetails = "Computer Shop Management System\n" +
                                   "Version 1.0\n\n" +
                                   "Developed by:\n" +
                                   "-----------------------------------\n" +
                                   "• Harsha Maduranga\n" +
                                   "• Sahan Maduranga\n" +
                                   "• Kavindu Sadan\n" +
                                   "• Senuri Chamodya\n" +
                                   "• Tharushi Nethmini\n\n" +
                                   "© 2026 All Rights Reserved.";

            MessageBox.Show(systemDetails, "System & Developer Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 4. LOGOUT BUTTON CLICK (Updated to handle btnLogout)
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                login loginForm = new login();
                loginForm.Show();
                this.Close(); // Closes dashboard completely
            }
        }

        // ==========================================================
        // Designer Placeholders - Leave these alone so the build passes
        // ==========================================================
        private void label1_Click(object sender, EventArgs e) { }
        private void guna2Button1_Click(object sender, EventArgs e) { }
        private void guna2CirclePictureBox1_Click(object sender, EventArgs e) { }
        private void guna2GradientButton2_Click(object sender, EventArgs e) { }
        private void btnReports_Click(object sender, EventArgs e) { }
        private void guna2TextBox1_TextChanged(object sender, EventArgs e) { }
        private void btnReport_Click(object sender, EventArgs e) { }
        private void guna2HtmlLabel1_Click(object sender, EventArgs e) { }
        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e) { }
        private void guna2GradientButton2_Click_1(object sender, EventArgs e) { }
        private void guna2CirclePictureBox1_Click_1(object sender, EventArgs e) { }
        private void guna2HtmlLabel2_Click(object sender, EventArgs e) { }

        private void btnProduct_Click(object sender, EventArgs e)
        {

        }
    }
}