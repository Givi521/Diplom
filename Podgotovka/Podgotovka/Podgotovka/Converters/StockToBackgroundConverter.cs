using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Podgotovka.Converters
{
    public class StockToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value != null && int.TryParse(value.ToString(), out int stock))
                {
                    if (stock == 0)
                    {
                        return new SolidColorBrush(Colors.LightBlue);
                    }
                }
            }
            catch { }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}