using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace AnnuaireCA.Converter
{
 

    public class TelToVisibleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return false;

            var tel = value.ToString();

            //    return !string.IsNullOrWhiteSpace(tel) && tel != "0";

            if (string.IsNullOrWhiteSpace(tel) || tel == "0")
                return false;



            return true;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value;
    }



}
