using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract12.ValidationRules
{
    public class Password : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var password = (value ?? "").ToString().Trim();
            if (string.IsNullOrEmpty(password))
                return new ValidationResult(false, "Пароль является обязателен");

            if (password.Length < 8)
                return new ValidationResult(false, "Пароль должен быть ≥ 8 символов");

            if (!password.Any(char.IsLower))
                return new ValidationResult(false, "Должна быть хотя бы одна строчная буква");

            if (!password.Any(char.IsUpper))
                return new ValidationResult(false, "Должна быть хотя бы одна заглавная буква");

            if (!password.Any(char.IsDigit))
                return new ValidationResult(false, "Должна быть хотя бы одна цифра");

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
                return new ValidationResult(false, "Должен быть хотя бы один спецсимвол");

            return ValidationResult.ValidResult;
        }
    }
}
