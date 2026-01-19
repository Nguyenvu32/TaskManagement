using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MauiApp3.Converters
{
    public class SummaryMultiConverter
    {
            public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
            {
                if (values != null && values.Length == 2 &&
                    values[0] is int completed &&
                    values[1] is int total)
                {
                    return $"Completed: {completed} / {total}";
                }
                return "Completed: 0 / 0";
            }

            public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
    }
}

