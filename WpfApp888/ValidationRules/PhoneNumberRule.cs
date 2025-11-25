using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfApp888.ValidationRules
{
    public class PhoneNumberRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Номер телефона обязателен");
            string digits = new string(input.Where(char.IsDigit).ToArray());

            if (digits.Length != 11)
                return new ValidationResult(false, "Номер телефона должен содержать 11 цифр");

            if (!digits.StartsWith("8"))
                return new ValidationResult(false, "Номер телефона должен начинаться с 8");

            if (input.Any(c => !char.IsDigit(c) && c != ' ' && c != '-' && c != '(' && c != ')'))
                return new ValidationResult(false, "Номер телефона должен содержать только цифры и разрешенные символы");

            return ValidationResult.ValidResult;
        }
    }
}
