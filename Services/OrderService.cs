using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using GameStoreSystem.Data;

namespace GameStoreSystem.Services
{
    public class OrderService
    {
        private readonly DatabaseHelper db = new DatabaseHelper();

        /// <summary>
        /// Executes a safe database transaction to purchase a single digital game.
        /// Fulfills the requirement for a transaction record system.
        /// </summary>
        public bool PurchaseGame(int userId, int gameId, decimal gamePrice, decimal currentBalance)
        {
            // 1. Core Verification Check
            if (currentBalance < gamePrice)
            {
                MessageBox.Show("Transaction Denied: Insufficient store balance funds.", "Payment Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            SqlConnection con = null;
            SqlTransaction transaction = null;

            try
            {
                con = db.GetConnection();
                con.Open();

                // Start local atomic transaction execution context
                transaction = con.BeginTransaction();

                // STEP A: Deduct money balance directly from the purchasing customer user account record
                string updateBalanceQuery = "UPDATE Users SET Balance = Balance - @Price WHERE UserID = @UserID";
                using (SqlCommand cmd = new SqlCommand(updateBalanceQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Price", gamePrice);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }

                // STEP B: Append a primary invoice tracking record entry inside the system Orders table logs
                string insertOrderQuery = "INSERT INTO Orders (UserID, OrderDate) OUTPUT INSERTED.OrderID VALUES (@UserID, GETDATE())";
                int newOrderId = 0;
                using (SqlCommand cmd = new SqlCommand(insertOrderQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    // FIX: Convert.ToInt32 handles SQL Server's numeric scalar returns perfectly
                    newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // STEP C: Append specific contextual metadata details straight into item OrderDetails mappings
                string insertDetailsQuery = @"INSERT INTO OrderDetails (OrderID, GameID, Quantity, PriceAtPurchase) 
                                      VALUES (@OrderID, @GameID, 1, @Price)";
                using (SqlCommand cmd = new SqlCommand(insertDetailsQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@OrderID", newOrderId);
                    cmd.Parameters.AddWithValue("@GameID", gameId);
                    cmd.Parameters.AddWithValue("@Price", gamePrice);
                    cmd.ExecuteNonQuery();
                }

                // Everything processed smoothly without encountering pipeline exceptions - Commit changes safely
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Safety rollback catch routine to maintain relational structural schema consistency
                transaction?.Rollback();
                MessageBox.Show("Transaction failed and was reverted safely: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                con?.Close();
            }
        }
        /// <summary>
        /// Adds a specified amount of money directly into a customer's database account record.
        /// </summary>
        public bool RechargeWallet(int userId, decimal amount)
        {
            // Guard clause to reject negative numbers or zero deposits
            if (amount <= 0) return false;

            string query = "UPDATE Users SET Balance = Balance + @Amount WHERE UserID = @UserID";
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Recharge failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}