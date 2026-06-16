using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using GameStoreSystem.Data;
using GameStoreSystem.Models;

namespace GameStoreSystem.Services
{
    public class GameService
    {
        
        private readonly DatabaseHelper db = new DatabaseHelper();

        
        public List<Game> GetAllGames()
        {
            List<Game> games = new List<Game>();
            string query = "SELECT GameID, Title, Genre, Price FROM Games";

            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            games.Add(new Game
                            {
                                GameID = Convert.ToInt32(reader["GameID"]),
                                Title = reader["Title"].ToString(),
                                Genre = reader["Genre"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading games: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return games;
        }

        
        public List<Game> SearchGames(string searchTerm)
        {
            List<Game> games = new List<Game>();
            string query = @"SELECT GameID, Title, Genre, Price FROM Games 
                             WHERE Title LIKE @Search OR Genre LIKE @Search";

            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        
                        cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                games.Add(new Game
                                {
                                    GameID = Convert.ToInt32(reader["GameID"]),
                                    Title = reader["Title"].ToString(),
                                    Genre = reader["Genre"].ToString(),
                                    Price = Convert.ToDecimal(reader["Price"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching games: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return games;
        }

        
        public bool AddGame(string title, string genre, decimal price)
        {
            string query = "INSERT INTO Games (Title, Genre, Price) VALUES (@Title, @Genre, @Price)";
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@Genre", genre);
                        cmd.Parameters.AddWithValue("@Price", price);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding game: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        
        public bool UpdateGame(int gameId, string title, string genre, decimal price)
        {
            string query = "UPDATE Games SET Title = @Title, Genre = @Genre, Price = @Price WHERE GameID = @GameID";
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@GameID", gameId);
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@Genre", genre);
                        cmd.Parameters.AddWithValue("@Price", price);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating game: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        
        public bool DeleteGame(int gameId)
        {
            string query = "DELETE FROM Games WHERE GameID = @GameID";
            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@GameID", gameId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting game: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}