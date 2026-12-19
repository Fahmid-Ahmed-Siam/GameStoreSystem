using GameStoreSystem.Data;
using GameStoreSystem.Models;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GameStoreSystem.Services
{
    public class AuthService
    {
        private readonly DatabaseHelper db = new DatabaseHelper();

        public User Login(string username, string password)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = @"SELECT UserID, Username, Role, Balance 
                                   FROM Users 
                                   WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserID = Convert.ToInt32(reader["UserID"]),
                                    Username = reader["Username"].ToString(),
                                    Role = reader["Role"].ToString(),
                                    Balance = Convert.ToDecimal(reader["Balance"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            return null;
        }
        public bool Register(string username, string password)
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                    // Check if username already exists
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", username);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                            return false; // Username already taken
                    }

                    // Insert new user
                    string insertQuery = @"INSERT INTO Users (Username, Password, Role, Balance) 
                                 VALUES (@Username, @Password, 'User', 1000)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }
    }
}