using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace WineshopManagerClient.Converters;

// Converts IsLowStock (bool) into a background color for the stock badge.
// true  (low stock)  → red
// false (stock OK)   → green
public class StockBadgeColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isLowStock && isLowStock)
        {
            return new SolidColorBrush(Color.FromRgb(220, 38, 38));   // red
        }

        return new SolidColorBrush(Color.FromRgb(22, 163, 74));      // green
    }

    // ConvertBack is not needed — we only go from bool → color, never the reverse.
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

// Converts IsLowStock (bool) into a text label for the stock badge.
public class StockBadgeTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isLowStock && isLowStock)
        {
            return "Low";
        }

        return "OK";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
