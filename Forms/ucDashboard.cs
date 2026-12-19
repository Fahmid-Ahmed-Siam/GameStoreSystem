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

                    // 1. Calculate Total System Revenue from OrderDetails
                    string salesQuery = "SELECT ISNULL(SUM(Quantity * PriceAtPurchase), 0) FROM OrderDetails";
                    using (SqlCommand cmd = new SqlCommand(salesQuery, con))
                    {
                        decimal totalSales = Convert.ToDecimal(cmd.ExecuteScalar());
                        // Enforce the Bangladeshi Taka formatting style natively without decimals
                        lblTotalSales.Text = totalSales.ToString("C0", bdCulture);
                    }

                    // 2. Count Total Unique Games in Catalog
                    string gamesQuery = "SELECT COUNT(*) FROM Games";
                    using (SqlCommand cmd = new SqlCommand(gamesQuery, con))
                    {
                        int totalGames = Convert.ToInt32(cmd.ExecuteScalar());
                        lblTotalGames.Text = totalGames.ToString();
                    }

                    // 3. Count Total Registered Customers (Excluding Admin accounts)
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
    }
}