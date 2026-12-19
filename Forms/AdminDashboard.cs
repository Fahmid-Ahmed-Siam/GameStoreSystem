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

        // Overloaded constructor called from your login pipeline routing loop
        public AdminDashboard(User adminUser) : this()
        {
            currentAdmin = adminUser;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            // Instantly load the dynamic statistics metrics control upon initial form render
            LoadDashboardOverview();
        }

        /// <summary>
        /// Core Helper Method: Swaps out the contents of the main panel workspace cleanly.
        /// </summary>
        private void ShowControl(UserControl userControl)
        {
            panelMain.Controls.Clear();
            userControl.Dock = DockStyle.Fill;
            panelMain.Controls.Add(userControl);
        }

        /// <summary>
        /// Loads the dynamic user control metric overview rather than static labels.
        /// </summary>
        private void LoadDashboardOverview()
        {
            // Instantiate your new dynamic stats metric user control
            ucDashboard dashboardControl = new ucDashboard();

            // Clear the main viewing panel canvas panelMain and render it full frame
            ShowControl(dashboardControl);

            // Explicitly run the database queries right now to fetch the newest counts
            dashboardControl.CalculateSystemMetrics();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboardOverview();
        }

        private void btnManageGames_Click(object sender, EventArgs e)
        {
            // Safely injects the game CRUD panel component inside a method context
            ShowControl(new ucManageGames());
        }

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            // Create a fresh instance of the screen control
            ucViewOrders viewOrdersControl = new ucViewOrders();

            // Force the panel container to display it fresh
            ShowControl(viewOrdersControl);

            // Explicitly command the internal data-pull function to run right now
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
    }
}