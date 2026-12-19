using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GameStoreSystem.Models;
using GameStoreSystem.Services;

namespace GameStoreSystem.Forms
{
    public partial class ucManageGames : UserControl
    {
        private readonly GameService gameService = new GameService();
        private int selectedGameId = -1; // -1 represents that no record is currently selected for editing

        public ucManageGames()
        {
            InitializeComponent();
        }

        private void ucManageGames_Load(object sender, EventArgs e)
        {
            RefreshGameGrid();
        }

        /// <summary>
        /// Calls the data service tier to sync the database to the visual table layout grid
        /// </summary>
        private void RefreshGameGrid()
        {
            List<Game> games = gameService.GetAllGames();
            dgvGames.DataSource = null; // Detach any old internal collection tracking references
            dgvGames.DataSource = games;

            // Apply premium formatting styling adjustments if columns generated correctly
            if (dgvGames.Columns["GameID"] != null) dgvGames.Columns["GameID"].HeaderText = "Database ID";
            if (dgvGames.Columns["Title"] != null) dgvGames.Columns["Title"].Width = 260;
            if (dgvGames.Columns["Genre"] != null) dgvGames.Columns["Genre"].Width = 160;
            if (dgvGames.Columns["Price"] != null) dgvGames.Columns["Price"].DefaultCellStyle.Format = "C2"; // Auto-format to regional currency symbol formats
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFormInputs(out string title, out string genre, out decimal price)) return;

            if (gameService.AddGame(title, genre, price))
            {
                MessageBox.Show($"{title} has been written successfully into store distribution records.", "Addition Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                RefreshGameGrid();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedGameId == -1)
            {
                MessageBox.Show("Please highlight a specific game line inside the catalog table below before requesting data corrections.", "Selection Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFormInputs(out string title, out string genre, out decimal price)) return;

            if (gameService.UpdateGame(selectedGameId, title, genre, price))
            {
                MessageBox.Show("Database record parameters have been updated smoothly.", "Update Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                RefreshGameGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedGameId == -1)
            {
                MessageBox.Show("Please choose a target game item row below to permanently delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmation = MessageBox.Show("Warning! Dropping this listing might conflict with existing orders. Are you completely certain you want to purge this record?", "Confirm Record Destruction", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
            if (confirmation == DialogResult.Yes)
            {
                if (gameService.DeleteGame(selectedGameId))
                {
                    MessageBox.Show("The product has been scrubbed from system tables.", "Record Erased", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    RefreshGameGrid();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        /// <summary>
        /// Captures row clicks and populates input forms automatically.
        /// To wire this up, double-click the CellClick event under the lighting bolt tab in your DataGridView's properties.
        /// </summary>
        private void dgvGames_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ignores sorting or header category column click events
            {
                DataGridViewRow row = dgvGames.Rows[e.RowIndex];

                selectedGameId = Convert.ToInt32(row.Cells["GameID"].Value);
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtGenre.Text = row.Cells["Genre"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            selectedGameId = -1;
            txtTitle.Clear();
            txtGenre.Clear();
            txtPrice.Clear();
            dgvGames.ClearSelection();
        }

        private bool ValidateFormInputs(out string title, out string genre, out decimal price)
        {
            title = txtTitle.Text.Trim();
            genre = txtGenre.Text.Trim();
            price = 0;

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(genre))
            {
                MessageBox.Show("All database catalog entry inputs require non-empty text definitions.", "Data Entry Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show("Product distribution pricing metrics require valid, positive decimal numbers.", "Pricing Type Discrepancy", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
    }
}