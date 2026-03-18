using System.Windows;
using WineshopManagerClient.Services;

namespace WineshopManagerClient;

public partial class App : Application
{
    // One shared instance for the whole app — this holds the JWT token.
    // Any future window/page that needs to call the API receives this same instance.
    public static ApiService ApiService { get; } = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Step 1: Show login window. ShowDialog() blocks until the window closes.
        var loginWindow = new LoginWindow(ApiService);
        var loggedIn = loginWindow.ShowDialog() == true;

        if (!loggedIn)
        {
            // User closed the login window without logging in → quit the app
            Shutdown();
            return;
        }

        // Step 2: Login succeeded — open the main window
        var mainWindow = new MainWindow();
        mainWindow.Show();

        // From now on, closing the main window will close the app
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        MainWindow = mainWindow;
    }
}
