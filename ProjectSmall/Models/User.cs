using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectSmall.Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique, NotNull]
        public string Username { get; set; } = string.Empty;

        [NotNull]
        public string Email { get; set; } = string.Empty;

        [NotNull]
        public string Password { get; set; } = string.Empty;

        public int Rating { get; set; } = 1000;

        public int GamesPlayed { get; set; } = 0;

        public int GamesWon { get; set; } = 0;
    }
}
