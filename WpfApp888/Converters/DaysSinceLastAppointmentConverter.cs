using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace WpfApp888.Converters
{
    public class DaysSinceLastAppointmentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ObservableCollection<AppointmentStory> appointments && appointments.Any())
            {
                var lastAppointment = appointments
                    .Where(a => DateTime.TryParse(a.Date, out _))
                    .OrderByDescending(a => DateTime.Parse(a.Date))
                    .FirstOrDefault();

                if (lastAppointment != null && DateTime.TryParse(lastAppointment.Date, out DateTime lastDate))
                {
                    int days = (DateTime.Now - lastDate).Days;
                    return days == 0 ? "Последний прием сегодня" : $"{days} дней с последнего приема";
                }
            }

            return "Первый прием в клинике";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
