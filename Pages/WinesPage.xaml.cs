using System.Windows;
using System.Windows.Controls;
using WineshopManagerClient.Services;

namespace WineshopManagerClient.Pages;

public partial class WinesPage : UserControl
{
    public WinesPage()
    {
        InitializeComponent();

        // Loaded fires once the page is displayed on screen.
        // We use it to trigger the API call (like Vue's onMounted).
        Loaded += WinesPage_Loaded;
    }

    private async void WinesPage_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var wines = await ApiService.Instance.GetWinesAsync();

            // ItemsSource is how you feed data into a DataGrid.
            // Once set, the grid renders one row per item in the list.
            WinesGrid.ItemsSource = wines;
        }
        catch (Exception)
        {
            ErrorText.Text = "Failed to load wines. Is the API running?";
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
