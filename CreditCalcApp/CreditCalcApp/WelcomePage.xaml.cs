using Xamarin.Forms;

namespace CreditCalcApp
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        async void OnSignInClicked(object sender, System.EventArgs e)
        {
            string username = UsernameEntry.Text;
            string password = PasswordEntry.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ErrorLabel.Text = "Заполните все поля";
                ErrorLabel.IsVisible = true;
                return;
            }
            ErrorLabel.IsVisible = false;
            await Navigation.PushAsync(new MainPage(username));
        }
    }
}
