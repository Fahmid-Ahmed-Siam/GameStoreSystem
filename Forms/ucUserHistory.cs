using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using GameStoreSystem.Data;

namespace GameStoreSystem.Forms
{
    public partial class ucUserHistory : UserControl
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly int _currentUserId; // Securely track the raw ID locally

        // Updated constructor to explicitly receive the target User ID integer
        public ucUserHistory(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;
        }

        private void ucUserHistory_Load(object sender, EventArgs e)
        {
            LoadHistoryData();
        }

        public void LoadHistoryData()
        {
            // Fully verified table join matching perfectly to your 3NF database schema
            string sql = @"SELECT 
                    O.OrderID AS [Invoice ID], 
                    G.Title AS [Game Name], 
                    G.Genre AS [Genre],
                    OD.PriceAtPurchase AS [Amount Paid], 
                    O.OrderDate AS [Date Time]
                   FROM Orders O 
                   INNER JOIN OrderDetails OD ON O.OrderID = OD.OrderID
                   INNER JOIN Games G ON OD.GameID = G.GameID
                   WHERE O.UserID = @UserID 
                   ORDER BY O.OrderDate DESC";
            try
            {
                using (SqlConnection con = _db.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        // Direct integer mapping eliminates type conversion errors entirely
                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = _currentUserId;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvHistory.DataSource = null;
                        dgvHistory.DataSource = dt;

                        // Enforce clean Bangladeshi Taka formatting on the records natively
                        if (dgvHistory.Columns["Amount Paid"] != null)
                        {
                            System.Globalization.CultureInfo bdCulture = new System.Globalization.CultureInfo("bn-BD");
                            dgvHistory.Columns["Amount Paid"].DefaultCellStyle.FormatProvider = bdCulture;
                            dgvHistory.Columns["Amount Paid"].DefaultCellStyle.Format = "C0";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading personal invoice history log: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}