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
    public class Login : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var login = (value ?? "").ToString().Trim();
            if (string.IsNullOrEmpty(login))
                return new ValidationResult(false, "Логин обязателен");

            if (login.Length < 5)
                return new ValidationResult(false, "Логин должен быть ≥5 символов");

            var context = BaseDbService.Instance.Context;
            var existing = context.Users.Any(u => u.Login.ToLower() == login.ToLower());
            if (existing)
                return new ValidationResult(false, "Логин уже занят");

            return ValidationResult.ValidResult;
        }
    }
}
