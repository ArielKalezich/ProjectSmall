using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectSmall.Models
{
    [Table("GameResults")]
    public class GameResult
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }

        public string TargetWord { get; set; } = string.Empty;

        public int AttemptsUsed { get; set; } 

        public bool IsWon { get; set; }

        public int RatingDelta { get; set; } 
    }
}
