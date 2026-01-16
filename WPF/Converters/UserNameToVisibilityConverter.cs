using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WPF.Converters
{
    public class UserNameToVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length < 2)
                return Visibility.Visible;

            string messageUser = values[0]?.ToString();
            string currentUser = values[1]?.ToString();

            return messageUser == currentUser
                ? Visibility.Collapsed   // ẩn tên của mình
                : Visibility.Visible;    // hiện tên người khác
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
