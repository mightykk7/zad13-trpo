using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract12.ValidationRules
{
    class Data : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (input == "")
            {
                return ValidationResult.ValidResult;
            }
            if (!DateTime.TryParse(input, out DateTime dateTime))
            {
                return new ValidationResult(false, "Введите датe корректно в формате dd.MM.yyyy");
            }
            if (Convert.ToDateTime(input) > DateTime.Now)
            {
                return new ValidationResult(false, "Введенная вами дата не существует на данный момент времени");
            }
            if (Convert.ToDateTime(input).Year < 1908)
            {
                return new ValidationResult(false, "Введеная вами дата не является действительной датой рождения");
            }
            return ValidationResult.ValidResult;
        }
    }
}
