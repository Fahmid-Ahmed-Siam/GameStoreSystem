using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using GameStoreSystem.Data;

namespace GameStoreSystem.Services
{
    public class OrderService
    {
        private readonly DatabaseHelper db = new DatabaseHelper();

        
        public bool PurchaseGame(int userId, int gameId, decimal gamePrice, decimal currentBalance)
        {
            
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

                
                transaction = con.BeginTransaction();

                
                string updateBalanceQuery = "UPDATE Users SET Balance = Balance - @Price WHERE UserID = @UserID";
                using (SqlCommand cmd = new SqlCommand(updateBalanceQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@Price", gamePrice);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }

                
                string insertOrderQuery = "INSERT INTO Orders (UserID, OrderDate) OUTPUT INSERTED.OrderID VALUES (@UserID, GETDATE())";
                int newOrderId = 0;
                using (SqlCommand cmd = new SqlCommand(insertOrderQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    
                    newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                
                string insertDetailsQuery = @"INSERT INTO OrderDetails (OrderID, GameID, Quantity, PriceAtPurchase) 
                                      VALUES (@OrderID, @GameID, 1, @Price)";
                using (SqlCommand cmd = new SqlCommand(insertDetailsQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@OrderID", newOrderId);
                    cmd.Parameters.AddWithValue("@GameID", gameId);
                    cmd.Parameters.AddWithValue("@Price", gamePrice);
                    cmd.ExecuteNonQuery();
                }

                
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                
                transaction?.Rollback();
                MessageBox.Show("Transaction failed and was reverted safely: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                con?.Close();
            }
        }
        
        public bool RechargeWallet(int userId, decimal amount)
        {
            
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