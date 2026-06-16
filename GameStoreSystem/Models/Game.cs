using System;

namespace GameStoreSystem.Models
{
    public class Game
    {
        public int GameID { get; set; }

        public string Title { get; set; }

        public string Genre { get; set; }

        public decimal Price { get; set; }
    }
}