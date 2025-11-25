using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfApp888.ValidationRules
{
    public class NameRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Это поле обязательно");

            if (!Regex.IsMatch(input, @"^[а-яА-Яa-zA-Z\- ]+$"))
                return new ValidationResult(false, "Можно использовать только буквы и дефис");

            if (input.Length < 2)
                return new ValidationResult(false, "Минимальная длина - 2 символа");

            return ValidationResult.ValidResult;
        }
    }
}
