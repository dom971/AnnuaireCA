using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace AnnuaireCA.Converters
{
    public class EmptyToNullConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return string.Empty;
       

            if (value is string str && string.IsNullOrWhiteSpace(str))
                return string.Empty;


            var tel = value.ToString();
       
            if (tel == "0")
                return string.Empty;

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value;
    }
}

