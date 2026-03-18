using System.Windows;
using WineshopManagerClient.Pages;

namespace WineshopManagerClient;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        ContentArea.Content = new HomePage();
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        ContentArea.Content = new HomePage();
    }

    private void WinesButton_Click(object sender, RoutedEventArgs e)
    {
        ContentArea.Content = new WinesPage();
    }
}