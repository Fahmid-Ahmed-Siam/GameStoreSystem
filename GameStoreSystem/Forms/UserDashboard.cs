using System;
using System.Windows.Forms;
using GameStoreSystem.Models;

namespace GameStoreSystem.Forms
{
    public partial class UserDashboard : Form
    {
        
        public User CurrentUser { get; private set; }

        public UserDashboard(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            this.Text = $"GameStore Customer Hub - Session: [{CurrentUser.Username}]";
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            
            LoadStoreView();
        }

        
        public void ShowDashboardWorkspace(UserControl mainContentControl)
        {
            panelMain.Controls.Clear();
            mainContentControl.Dock = DockStyle.Fill;
            panelMain.Controls.Add(mainContentControl);
        }

        private void LoadStoreView()
        {
            ShowDashboardWorkspace(new ucUserStore(this));
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            LoadStoreView();
        }

        private void btnRecharge_Click(object sender, EventArgs e)
        {
            ShowDashboardWorkspace(new ucUserRecharge(this));
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ucUserHistory historyControl = new ucUserHistory(CurrentUser.UserID);
            ShowDashboardWorkspace(historyControl);
            historyControl.LoadHistoryData();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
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