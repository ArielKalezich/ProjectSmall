using ProjectSmall.Models;
using ProjectSmall.Services;
using ProjectSmall.ViewModels.ProjectSmall.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace ProjectSmall.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        private const int MaxRows = 6;
        private const int WordLength = 5;

        private readonly WordleGameService _gameService;
        private readonly IDatabaseService _dbService;
        private User? _currentUser;

        private string _targetWord = string.Empty;
        private int _currentRow;
        private int _currentCol;
        private bool _isGameOver;
        private string _statusMessage = "נחש מילה בת 5 אותיות";

        // ObservableCollection בא כדי לאפשר לממשק המשתמש להתעדכן אוטומטית כאשר הערכים משתנים
        public ObservableCollection<TileViewModel> Board { get; } = [];

        public string[] TopRowKeys { get; } = ["Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P"];
        public string[] MiddleRowKeys { get; } = ["A", "S", "D", "F", "G", "H", "J", "K", "L"];
        public string[] BottomRowKeys { get; } = ["ENTER", "Z", "X", "C", "V", "B", "N", "M", "DEL"];

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsGameOver
        {
            get => _isGameOver;
            set
            {
                if (_isGameOver != value)
                {
                    _isGameOver = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand KeyPressCommand { get; }
        public ICommand NewGameCommand { get; }

        public GameViewModel(WordleGameService gameService, IDatabaseService dbService)
        {
            _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
            _dbService = dbService ?? throw new ArgumentNullException(nameof(dbService));

            for (int i = 0; i < MaxRows * WordLength; i++)
                Board.Add(new TileViewModel());

            KeyPressCommand = new Command<string>(async key => await HandleKeyPressAsync(key));
            NewGameCommand = new Command(StartNewGame);

            StartNewGame();
        }

        public void SetUser(User user)
        {
            _currentUser = user;
            StatusMessage = $"בהצלחה, {user.Username}! (דירוג: {user.Rating})";
        }

        public void StartNewGame()
        {
            _targetWord = _gameService.GetRandomWord().ToUpperInvariant();
            _currentRow = 0;
            _currentCol = 0;
            IsGameOver = false;

            StatusMessage = _currentUser is null
                ? "נחש מילה בת 5 אותיות"
                : $"משחק חדש, {_currentUser.Username}!";

            foreach (var tile in Board)
            {
                tile.Letter = string.Empty;
                tile.State = LetterStates.None;
            }
        }

        private async Task HandleKeyPressAsync(string? key)
        {
            if (IsGameOver || string.IsNullOrWhiteSpace(key))
                return;
            // טיפול במקש DEL
            if (key == "DEL")
            {
                if (_currentCol > 0)
                {
                    _currentCol--;
                    Board[_currentRow * WordLength + _currentCol].Letter = string.Empty;
                }
                return;
            }
            // טיפול במקש ENTER
            if (key == "ENTER")
            {
                await SubmitCurrentRowAsync();
                return;
            }
            // טיפול במקש אותיות
            if (_currentCol < WordLength && key.Length == 1 && char.IsLetter(key[0]))
            {
                Board[_currentRow * WordLength + _currentCol].Letter = char.ToUpperInvariant(key[0]).ToString();
                _currentCol++;
            }
        }

        private async Task SubmitCurrentRowAsync()
        {
            if (_currentCol < WordLength)
            {
                StatusMessage = "יש להשלים 5 אותיות לפני שליחה.";
                return;
            }

            char[] guessChars = new char[WordLength];
            for (int c = 0; c < WordLength; c++)
            {
                string tileLetter = Board[_currentRow * WordLength + c].Letter;
                guessChars[c] = string.IsNullOrEmpty(tileLetter) ? ' ' : tileLetter[0];
            }

            string guess = new string(guessChars);
            LetterTile[] evaluation = _gameService.EvaluateGuess(guess, _targetWord);

            for (int c = 0; c < WordLength; c++)
            {
                var tile = Board[_currentRow * WordLength + c];
                tile.State = evaluation[c].State;
            }

            bool won = guess == _targetWord;
            _currentRow++;
            _currentCol = 0;

            if (won)
            {
                IsGameOver = true;
                StatusMessage = $"כל הכבוד! ניחשת ב-{_currentRow} ניסיונות.";
                await SaveResultAsync(isWon: true, attempts: _currentRow);
            }
            else if (_currentRow >= MaxRows)
            {
                IsGameOver = true;
                StatusMessage = $"נגמרו הניסיונות. המילה הייתה: {_targetWord}";
                await SaveResultAsync(isWon: false, attempts: MaxRows);
            }
        }

        private async Task SaveResultAsync(bool isWon, int attempts)
        {
            if (_currentUser is null)
                return;

            var result = new GameResult
            {
                UserId = _currentUser.Id,
                TargetWord = _targetWord,
                IsWon = isWon,
            };

            await _dbService.AddGameResultAsync(result);

            _currentUser.GamesPlayed += 1;
            if (isWon)
            {
                _currentUser.GamesWon += 1;
                _currentUser.Rating += Math.Max(10, 40 - (attempts - 1) * 5);
            }
            else
            {
                _currentUser.Rating = Math.Max(0, _currentUser.Rating - 15);
            }

            await _dbService.UpdateUserAsync(_currentUser);
        }
    }
}
