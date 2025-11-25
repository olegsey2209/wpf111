using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace WpfApp888.Converters
{
    public class AgeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || string.IsNullOrEmpty(value.ToString()))
                return "Дата рождения не указана";

            if (DateTime.TryParse(value.ToString(), out DateTime birthday))
            {
                int age = DateTime.Now.Year - birthday.Year;
                if (DateTime.Now < birthday.AddYears(age)) age--;

                string adultInfo = age >= 18 ? " (совершеннолетний)" : " (несовершеннолетний)";
                return $"{age} лет{adultInfo}";
            }

            return "Неверный формат даты";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
