using ProjectSmall.Models;
using ProjectSmall.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace ProjectSmall.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _hasError = false;
        private bool _isRegisterMode = false;

        public event Action<User>? LoginSucceeded;

        public LoginViewModel(DatabaseService dbService)
        {
            _dbService = dbService;

            SubmitCommand = new Command(async () => await SubmitAsync());
            ToggleModeCommand = new Command(ToggleMode);
        }

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool HasError
        {
            get => _hasError;
            set
            {
                if (_hasError != value)
                {
                    _hasError = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsRegisterMode
        {
            get => _isRegisterMode;
            set
            {
                if (_isRegisterMode != value)
                {
                    _isRegisterMode = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ScreenTitle));
                    OnPropertyChanged(nameof(SubmitButtonText));
                    OnPropertyChanged(nameof(SwitchModeButtonText));
                }
            }
        }

        public string ScreenTitle => IsRegisterMode ? "הרשמה למשחק" : "כניסה לחשבון";

        public string SubmitButtonText => IsRegisterMode ? "הרשמה" : "כניסה";

        public string SwitchModeButtonText => IsRegisterMode
            ? "כבר יש לך משתמש? עבור לכניסה"
            : "משתמש חדש? הירשם כאן";

        public ICommand SubmitCommand { get; }
        public ICommand ToggleModeCommand { get; }

        private void ToggleMode()
        {
            IsRegisterMode = !IsRegisterMode;
            ClearError();
        }

        private void SetError(string message)
        {
            ErrorMessage = message;
            HasError = true;
        }

        private void ClearError()
        {
            ErrorMessage = string.Empty;
            HasError = false;
        }

        private (bool IsValid, string Error) ValidateRegistrationInputs(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                return (false, "שם משתמש חייב להכיל לפחות 3 תווים.");

            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return (false, "כתובת אימייל אינה תקינה.");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return (false, "סיסמה חייבת להכיל לפחות 6 תווים.");

            return (true, string.Empty);
        }

        private async Task SubmitAsync()
        {
            ClearError();
            string cleanUsername = Username.Trim();
            string cleanEmail = Email.Trim();

            if (IsRegisterMode)
            {
                var validation = ValidateRegistrationInputs(cleanUsername, cleanEmail, Password);
                if (!validation.IsValid)
                {
                    SetError(validation.Error);
                    return;
                }

                User? existingUser = await _dbService.GetUserByUsernameAsync(cleanUsername);
                if (existingUser != null)
                {
                    SetError("שם המשתמש כבר קיים במערכת.");
                    return;
                }

                var newUser = new User
                {
                    Username = cleanUsername,
                    Email = cleanEmail,
                    Password = Password,
                    Rating = 1000,
                    GamesPlayed = 0,
                    GamesWon = 0
                };

                await _dbService.AddUserAsync(newUser);
                LoginSucceeded?.Invoke(newUser);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(cleanUsername) || string.IsNullOrWhiteSpace(Password))
                {
                    SetError("יש להזין שם משתמש וסיסמה.");
                    return;
                }

                User? user = await _dbService.GetUserByUsernameAsync(cleanUsername);
                if (user == null || user.Password != Password)
                {
                    SetError("שם משתמש או סיסמה שגויים.");
                    return;
                }

                LoginSucceeded?.Invoke(user);
            }
        }
    }
}