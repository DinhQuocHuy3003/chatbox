using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WPF.Converters
{
    public class UserNameToAlignmentConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return HorizontalAlignment.Left;

            string messageUser = values[0]?.ToString();
            string currentUser = values[1]?.ToString();

            return messageUser == currentUser
                ? HorizontalAlignment.Right
                : HorizontalAlignment.Left;
        }

        public object[] ConvertBack(object values, Type[] targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}