using Pract12.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract12.ValidationRules
{
    public class Email : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var email = (value ?? "").ToString().Trim();
            if (string.IsNullOrEmpty(email))
                return new ValidationResult(false, "Email обязателен");

            if (!email.Contains("@"))
                return new ValidationResult(false, "Некорректный email (должен содержать @)");

            var context = BaseDbService.Instance.Context;
            var existing = context.Users.Any(u => u.Email.ToLower() == email.ToLower());
            if (existing)
                return new ValidationResult(false, "Email уже используется");

            return ValidationResult.ValidResult;
        }
    }
}
