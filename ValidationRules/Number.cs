using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract12.ValidationRules
{
    public class Number : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string phone = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(phone))
                return new ValidationResult(false, "Номер телефона обязателен");

            if (phone.StartsWith("+7"))
            {
                if (phone.Length != 12)
                    return new ValidationResult(false, "Номер должен содержать 11 цифр (формат: +79001234567)");

                for (int i = 2; i < phone.Length; i++)
                {
                    if (!char.IsDigit(phone[i]))
                        return new ValidationResult(false, "После '+7' должны идти только цифры");
                }
            }
            else if (phone.StartsWith("8"))
            {
                if (phone.Length != 11)
                    return new ValidationResult(false, "Номер с '8' должен содержать 11 цифр (формат: 89001234567)");

                for (int i = 1; i < phone.Length; i++)
                {
                    if (!char.IsDigit(phone[i]))
                        return new ValidationResult(false, "В номере должны быть только цифры");
                }
            }
            else
            {
                return new ValidationResult(false, "Номер должен начинаться с '+7' или '8'");
            }

            return ValidationResult.ValidResult;
        }
    }
}
