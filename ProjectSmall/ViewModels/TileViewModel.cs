using ProjectSmall.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectSmall.ViewModels
{
    namespace ProjectSmall.ViewModels
    {
        public class TileViewModel : BaseViewModel
        {
            private string _letter = string.Empty;
            private string _state = LetterStates.None;

            public string Letter
            {
                // => עובד כמו פונקציה שמחזירה את הערך של _letter
                get => _letter;
                set
                {
                    if (_letter != value)
                    {
                        _letter = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string State
            {
                get => _state;
                set
                {
                    if (_state != value)
                    {
                        _state = value;
                        OnPropertyChanged();
                        OnPropertyChanged(nameof(BackgroundColor));
                    }
                }
            }

            public Color BackgroundColor => State switch
            {
                LetterStates.Correct => Color.FromArgb("#16A34A"),
                LetterStates.Present => Color.FromArgb("#CA8A04"),
                LetterStates.Absent => Color.FromArgb("#4B5563"),
                _ => Color.FromArgb("#1F2937")
            };
        }
    }
}
