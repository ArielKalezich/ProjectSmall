using System;
using System.Collections.Generic;
using System.Text;


namespace ProjectSmall.Models
{
    public class LetterTile
    {
        public char Letter { get; set; }
        public string State { get; set; } = LetterStates.None;
        public LetterTile(char letter, string state)
        {
            Letter = letter;
            State = state;
        }
    }

}
