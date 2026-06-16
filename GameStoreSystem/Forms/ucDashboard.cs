using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using GameStoreSystem.Data;

namespace GameStoreSystem.Forms
{
    public partial class ucDashboard : UserControl
    {
        private readonly DatabaseHelper db = new DatabaseHelper();
        private readonly CultureInfo bdCulture = new CultureInfo("bn-BD");

        public ucDashboard()
        {
            InitializeComponent();
        }

        private void ucDashboard_Load(object sender, EventArgs e)
        {
            CalculateSystemMetrics();
        }

        public void CalculateSystemMetrics()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                 
                    string salesQuery = "SELECT ISNULL(SUM(Quantity * PriceAtPurchase), 0) FROM OrderDetails";
                    using (SqlCommand cmd = new SqlCommand(salesQuery, con))
                    {
                        decimal totalSales = Convert.ToDecimal(cmd.ExecuteScalar());
                        lblTotalSales.Text = totalSales.ToString("C0", bdCulture);
                    }

                    string gamesQuery = "SELECT COUNT(*) FROM Games";
                    using (SqlCommand cmd = new SqlCommand(gamesQuery, con))
                    {
                        int totalGames = Convert.ToInt32(cmd.ExecuteScalar());
                        lblTotalGames.Text = totalGames.ToString();
                    }

                    string usersQuery = "SELECT COUNT(*) FROM Users WHERE Role = 'User'";
                    using (SqlCommand cmd = new SqlCommand(usersQuery, con))
                    {
                        int totalUsers = Convert.ToInt32(cmd.ExecuteScalar());
                        lblTotalUsers.Text = totalUsers.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error compiling dashboard metrics: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelTotalUsers_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}