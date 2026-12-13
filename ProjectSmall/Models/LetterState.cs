using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectSmall.Models
{
    internal class LetterState
    {
            public const string None = "None";       // ריק / עוד לא נבדק
            public const string Absent = "Absent";   // האות לא קיימת במילה
            public const string Present = "Present"; // האות קיימת במילה אך במיקום אחר
            public const string Correct = "Correct"; // האות במיקום הנכון
        }
    }

