using System.Windows;
using WineshopManagerClient.Services;

namespace WineshopManagerClient;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        // Clear previous error
        ErrorText.Visibility = Visibility.Collapsed;

        var email = EmailBox.Text.Trim();
        var password = PasswordBox.Password;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ShowError("Please enter both email and password.");
            return;
        }

        LoginButton.IsEnabled = false;
        LoginButton.Content = "Logging in…";

        try
        {
            var token = await ApiService.Instance.LoginAsync(email, password);

            if (token is null)
            {
                ShowError("Invalid email or password.");
                return;
            }

            // Store the token — all future API calls will include it automatically
            ApiService.Instance.SetToken(token);

            DialogResult = true;
            Close();
        }
        catch (Exception)
        {
            ShowError("Cannot reach the server. Is the API running on localhost:5180?");
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoginButton.Content = "Login";
        }
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }
}
