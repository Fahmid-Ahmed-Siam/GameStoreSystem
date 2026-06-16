using System;
using System.Drawing;
using System.Windows.Forms;
using GameStoreSystem.Models;

namespace GameStoreSystem.Forms
{
    public partial class AdminDashboard : Form
    {
        private readonly User currentAdmin;

        public AdminDashboard()
        {
            InitializeComponent();
            this.Text = "Admin Dashboard - Game Store";
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public AdminDashboard(User adminUser) : this()
        {
            currentAdmin = adminUser;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardOverview();
        }

        private void ShowControl(UserControl userControl)
        {
            panelMain.Controls.Clear();
            userControl.Dock = DockStyle.Fill;
            panelMain.Controls.Add(userControl);
        }

        private void LoadDashboardOverview()
        {
            ucDashboard dashboardControl = new ucDashboard();

            ShowControl(dashboardControl);

            dashboardControl.CalculateSystemMetrics();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboardOverview();
        }

        private void btnManageGames_Click(object sender, EventArgs e)
        {
            ShowControl(new ucManageGames());
        }

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            ucViewOrders viewOrdersControl = new ucViewOrders();

            ShowControl(viewOrdersControl);

            viewOrdersControl.LoadAllTransactions();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show("Are you sure you want to sign out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}