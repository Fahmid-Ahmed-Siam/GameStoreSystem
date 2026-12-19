using System;
using System.Windows.Forms;
using GameStoreSystem.Models;
using GameStoreSystem.Services;
using GameStoreSystem.Forms;

namespace GameStoreSystem
{
    public partial class LoginForm : Form
    {
        private readonly AuthService auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("1. Button Clicked - Starting Login");

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password!");
                return;
            }

            MessageBox.Show($"2. Trying to login with: {txtUsername.Text}");

            User user = auth.Login(txtUsername.Text.Trim(), txtPassword.Text.Trim());

            if (user == null)
            {
                MessageBox.Show("3. Login Failed - Invalid credentials", "Login Failed");
                return;
            }

            MessageBox.Show($"4. Login Successful! Welcome {user.Username} ({user.Role})");

            if (user.Role == "Admin")
            {
                new AdminDashboard().Show();
            }
            else
            {
                new UserDashboard(user).Show();
            }

            this.Hide();
        }
        private void btnRegistration_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();        // Show as modal (better UX)

            // Optional: Clear fields after registration
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}