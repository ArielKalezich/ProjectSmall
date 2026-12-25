using System;
using System.Collections.Generic;
using System.Text;
using ProjectSmall.Models;

namespace ProjectSmall.Services
{
    

    public class WordleGameService
    {
        private static readonly string[] WordBank =
        [
            "APPLE", "BRAVE", "CRANE", "DREAM", "EAGLE",
            "FLAME", "GRAPE", "HOUSE", "LIGHT", "MANGO",
            "NIGHT", "OCEAN", "PLANT", "QUEST", "RIVER",
            "STONE", "TRAIN", "WATER", "WORLD", "ZEBRA"
        ];

        private readonly Random _random = new();

        public string GetRandomWord()
        {
            // בוחר מילה אקראית ממאגר המילים
            int index = _random.Next(WordBank.Length);
            return WordBank[index];
        }

        public LetterTile[] EvaluateGuess(string guess, string targetWord)
        {
            // ToUpperInvariant - ממירה את המחרוזת לאותיות גדולות ללא תלות בתרבות המקומית
            guess = guess.ToUpperInvariant();
            targetWord = targetWord.ToUpperInvariant();

            int length = targetWord.Length;
            var result = new LetterTile[length];
            var remainingCounts = new Dictionary<char, int>();

            // מעבר ראשון: אותיות במקום הנכון 
            for (int i = 0; i < length; i++)
            {
                if (guess[i] == targetWord[i])
                {
   
                    result[i] = new LetterTile(guess[i], LetterStates.Correct);
                }
                else
                {
                    result[i] = new LetterTile(guess[i], LetterStates.None);
                    // סופר את מספר הפעמים שהאות מופיעה במילה המטרה
                    // GetValueOrDefault - מחזיר את הערך של המפתח אם הוא קיים, אחרת מחזיר את הערך המוגדר 
                    remainingCounts[targetWord[i]] = remainingCounts.GetValueOrDefault(targetWord[i]) + 1;
                }
            }

            // מעבר שני: אותיות שקיימות במיקום אחר או לא קיימות 
            for (int i = 0; i < length; i++)
            {
                if (result[i].State == LetterStates.Correct)
                    continue;

                char ch = guess[i];
                if (remainingCounts.TryGetValue(ch, out int count) && count > 0)
                {
                    result[i] = new LetterTile(ch, LetterStates.Present);
                    remainingCounts[ch] = count - 1;
                }
                else
                {
                    result[i] = new LetterTile(ch, LetterStates.Absent);
                }
            }

            return result;
        }
    }
}
