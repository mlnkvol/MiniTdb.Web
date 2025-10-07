using System;
using System.Net.Mail;
using System.Text.RegularExpressions;
using MiniTdb.Web.Models;

namespace MiniTdb.Web.Services
{
    public class ValidationService
    {
        public (bool ok, string? normalized, string? error) ValidateValue(
            string? input, ColumnDefinition col)
        {

            if (col.IsRequired && string.IsNullOrWhiteSpace(input))
                return (false, null, $"Поле '{col.Name}' є обов'язковим");


            if (string.IsNullOrWhiteSpace(input))
                return (true, null, null);

            input = input.Trim();

            switch (col.Type)
            {
                case DataType.Integer:
                    if (!int.TryParse(input, out var iv))
                        return (false, null, $"'{col.Name}': очікується ціле число");
                    return (true, iv.ToString(), null);

                case DataType.Real:
                    if (!double.TryParse(input, System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out var dv))
                    {
                        // пробуємо ще з локаллю за замовчуванням
                        if (!double.TryParse(input, out dv))
                            return (false, null, $"'{col.Name}': очікується дійсне число");
                    }
                    return (true, dv.ToString(System.Globalization.CultureInfo.InvariantCulture), null);

                case DataType.Char:
                    if (input.Length != 1)
                        return (false, null, $"'{col.Name}': очікується 1 символ");
                    return (true, input, null);

                case DataType.String:
                    if (col.MaxLength.HasValue && input.Length > col.MaxLength.Value)
                        return (false, null, $"'{col.Name}': макс. довжина {col.MaxLength}");
                    return (true, input, null);

                case DataType.Email:
                    try
                    {
                        var _ = new MailAddress(input); // строгіша перевірка, ніж regex
                        return (true, input, null);
                    }
                    catch
                    {
                        return (false, null, $"'{col.Name}': некоректний email");
                    }

                case DataType.Enumeration:
                    if (col.AllowedValues.Count == 0)
                        return (false, null, $"'{col.Name}': множина значень не налаштована");
                    // Порівнюємо без регістру
                    var match = col.AllowedValues
                        .Find(s => string.Equals(s, input, StringComparison.OrdinalIgnoreCase));
                    if (match == null)
                        return (false, null, $"'{col.Name}': значення має бути одним з [{string.Join(", ", col.AllowedValues)}]");
                    return (true, match, null);

                default:
                    return (false, null, $"Невідомий тип для '{col.Name}'");
            }
        }
    }
}
