using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Podgotovka.Converters
{
    public class DiscountToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value != null && int.TryParse(value.ToString(), out int discount))
                {
                    if (discount > 15)
                    {
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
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