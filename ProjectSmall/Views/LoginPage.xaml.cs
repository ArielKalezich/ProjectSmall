using ProjectSmall.Models;
using ProjectSmall.ViewModels;

namespace ProjectSmall.Views
{
    public partial class LoginPage : ContentPage
    {
        private LoginViewModel _viewModel;

        public LoginPage(LoginViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.LoginSucceeded += OnLoginSucceeded;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _viewModel.LoginSucceeded -= OnLoginSucceeded;
        }

        private async void OnLoginSucceeded(User loggedInUser)
        {
            await DisplayAlertAsync("הצלחה", $"ברוך הבא, {loggedInUser.Username}!", "המשך");

         
        }
    }
}