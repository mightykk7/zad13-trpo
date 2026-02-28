using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract12.ValidationRules
{
    public class Name : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var name = (value ?? "").ToString().Trim();
            if (name == string.Empty)
            {
                return new ValidationResult(false, "Имя является обязательным");
            }
            foreach (char c in name)
            {
                if (!char.IsLetter(c))
                    return new ValidationResult(false, "Имя должно содержать только буквы");
            }
            return ValidationResult.ValidResult;
        }
    }
}
