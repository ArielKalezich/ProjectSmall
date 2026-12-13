using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectSmall.Models
{
    public class LetterTile
    {
        public char Letter { get; set; }
        public string State { get; set; } = LetterState.None;
    }
}
