using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using GameStoreSystem.Models;
using GameStoreSystem.Services;

namespace GameStoreSystem.Forms
{
    public partial class ucUserStore : UserControl
    {
        private readonly UserDashboard _parent;
        private readonly GameService _gameService = new GameService();
        private readonly OrderService _orderService = new OrderService();
        private readonly CultureInfo bdCulture = new CultureInfo("bn-BD");

        private int _selectedGameId = -1;
        private decimal _selectedGamePrice = 0.00m;
        private string _selectedGameTitle = string.Empty;

        public ucUserStore(UserDashboard parent)
        {
            InitializeComponent();
            _parent = parent;
        }

        private void ucUserStore_Load(object sender, EventArgs e)
        {
            // Safely update the labels right here where they physically exist!
            lblWelcome.Text = $"Welcome, {_parent.CurrentUser.Username}!";
            lblBalance.Text = $"Balance: {_parent.CurrentUser.Balance.ToString("C0", bdCulture)}";

            LoadGrid(_gameService.GetAllGames());
        }

        public void SearchStoreCatalog(string query)
        {
            LoadGrid(string.IsNullOrWhiteSpace(query) ? _gameService.GetAllGames() : _gameService.SearchGames(query));
        }

        private void LoadGrid(List<Game> items)
        {
            dgvShopGames.DataSource = null;
            dgvShopGames.DataSource = items;

            if (dgvShopGames.Columns["GameID"] != null) dgvShopGames.Columns["GameID"].Visible = false;
            if (dgvShopGames.Columns["Price"] != null)
            {
                dgvShopGames.Columns["Price"].DefaultCellStyle.FormatProvider = bdCulture;
                dgvShopGames.Columns["Price"].DefaultCellStyle.Format = "C0";
            }
        }

        private void dgvShopGames_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvShopGames.Rows[e.RowIndex];
                _selectedGameId = Convert.ToInt32(row.Cells["GameID"].Value);
                _selectedGameTitle = row.Cells["Title"].Value.ToString();
                _selectedGamePrice = Convert.ToDecimal(row.Cells["Price"].Value);
            }
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            if (_selectedGameId == -1)
            {
                MessageBox.Show("Please highlight an item row inside the shopping grid catalog first.", "Selection Required");
                return;
            }

            DialogResult res = MessageBox.Show($"Are you sure you want to purchase '{_selectedGameTitle}'?", "Confirm Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                if (_orderService.PurchaseGame(_parent.CurrentUser.UserID, _selectedGameId, _selectedGamePrice, _parent.CurrentUser.Balance))
                {
                    MessageBox.Show("Game successfully purchased!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Deduct balance from the current user session
                    _parent.CurrentUser.Balance -= _selectedGamePrice;

                    // Refresh the balance display on this screen instantly!
                    lblBalance.Text = $"Balance: {_parent.CurrentUser.Balance.ToString("C0", bdCulture)}";

                    // Reset grid selection parameters safely
                    dgvShopGames.ClearSelection();
                    _selectedGameId = -1;
                }
            }
        }
    }
}