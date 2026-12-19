using System;
using System.Windows.Forms;
using GameStoreSystem.Models;
using GameStoreSystem.Services;

namespace GameStoreSystem
{
    public partial class RegisterForm : Form
    {
        private readonly AuthService auth = new AuthService();

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and Password are required!", "Warning");
                return;
            }

            bool success = auth.Register(txtUsername.Text.Trim(), txtPassword.Text.Trim());

            if (success)
            {
                MessageBox.Show("Registration Successful! You can now login.", "Success");
                this.Close();   // Close register form
            }
            else
            {
                MessageBox.Show("Registration Failed! Username may already exist.", "Error");
            }
        }
    }
}