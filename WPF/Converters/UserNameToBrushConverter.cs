using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace WPF.Converters
{
    public class UserNameToBrushConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string messageUser = values[0]?.ToString();
            string currentUser = values[1]?.ToString();

            return messageUser == currentUser
                ? new SolidColorBrush(Color.FromRgb(0xDC, 0xF8, 0xC6))
                : new SolidColorBrush(Color.FromRgb(0xE5, 0xE5, 0xE5));
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object param, CultureInfo cul) => throw new NotImplementedException();
        }
    }
