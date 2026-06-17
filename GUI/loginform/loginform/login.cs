using System;
using System.Windows.Forms;

namespace loginform
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        // This runs when the login form first loads
        private void Form1_Load(object sender, EventArgs e)
        {
            // Add any initialization logic here if needed
        }

        // This handles the click event for your Guna UI Login Button
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            // Simple validation check: ensure username and password fields aren't empty
            if (string.IsNullOrWhiteSpace(guna2TextBox1.Text) || string.IsNullOrWhiteSpace(guna2TextBox2.Text))
            {
                MessageBox.Show("Please enter both Username and Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Dummy Authentication (Replace "admin" with your desired credentials or database check)
            if (guna2TextBox1.Text == "admin" && guna2TextBox2.Text == "1234")
            {
                MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the Dashboard Form
                // NOTE: Make sure you have added a Form named 'Dashboard' to your project!
                Dashboard mainDashboard = new Dashboard();
                mainDashboard.Show();

                // Hide the current login window
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Optional placeholders for your custom text boxes if you need to track live typing changes later
        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            // If the switch is turned ON, reveal the password text
            if (guna2ToggleSwitch1.Checked)
            {
                guna2TextBox2.UseSystemPasswordChar = false;
            }
            // If the switch is turned OFF, mask the password text with dots
            else
            {
                guna2TextBox2.UseSystemPasswordChar = true;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}