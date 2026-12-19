using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using GameStoreSystem.Data;

namespace GameStoreSystem.Forms
{
    public partial class ucViewOrders : UserControl
    {
        private readonly DatabaseHelper db = new DatabaseHelper();

        public ucViewOrders()
        {
            InitializeComponent();
        }

        private void ucViewOrders_Load(object sender, EventArgs e)
        {
            LoadAllTransactions();
        }

        public void LoadAllTransactions()
        {
            // Joins your 3NF tables to give the admin an informative system audit log
            string query = @"SELECT O.OrderID, U.Username, G.Title, OD.Quantity, OD.PriceAtPurchase, O.OrderDate 
                             FROM Orders O
                             JOIN Users U ON O.UserID = U.UserID
                             JOIN OrderDetails OD ON O.OrderID = OD.OrderID
                             JOIN Games G ON OD.GameID = G.GameID
                             ORDER BY O.OrderDate DESC";
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAdminOrders.DataSource = dt;

                    // Formatting columns cleanly
                    if (dgvAdminOrders.Columns["PriceAtPurchase"] != null)
                        dgvAdminOrders.Columns["PriceAtPurchase"].DefaultCellStyle.Format = "C0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction logs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAdminOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}