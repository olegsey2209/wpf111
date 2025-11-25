using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfApp888.ValidationRules
{
    public class DateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Дата обязательна");

            if (!DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                return new ValidationResult(false, "Дата должна быть в формате дд.мм.гггг (например: 15.07.2025)");

            if (date.Year < 1940)
                return new ValidationResult(false, "Дата не может быть раньше 1940 года");

            if (date > DateTime.Now)
                return new ValidationResult(false, "Дата не может быть в будущем");

            return ValidationResult.ValidResult;
        }
    }
}
