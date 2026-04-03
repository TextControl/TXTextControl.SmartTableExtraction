using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TextControl.TableDetection
{
    internal static class TextHelper
    {
        public static string NormalizeWhitespace(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return Regex.Replace(text.Trim(), @"\s+", " ");
        }

        public static string NormalizeForKey(string? text)
        {
            string value = NormalizeWhitespace(text).ToLowerInvariant();
            value = value.Replace("€", " eur ");
            value = value.Replace("%", " percent ");
            value = Regex.Replace(value, @"[^\p{L}\p{Nd}\s]", " ");
            value = Regex.Replace(value, @"\s+", " ").Trim();
            return value;
        }

        public static string TrimCompositeTitle(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Trim();
            return value.Length <= 120 ? value : value[..120].Trim();
        }

        public static bool IsMostlyNumeric(string value)
        {
            string cleaned = value
                .Replace("€", "", StringComparison.Ordinal)
                .Replace("$", "", StringComparison.Ordinal)
                .Replace("£", "", StringComparison.Ordinal)
                .Replace("%", "", StringComparison.Ordinal)
                .Replace(",", "", StringComparison.Ordinal)
                .Trim();

            return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out _) ||
                   decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("de-DE"), out _) ||
                   decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out _);
        }

        public static bool IsMoneyLike(string value)
        {
            return value.Contains("€", StringComparison.Ordinal) ||
                   value.Contains("$", StringComparison.Ordinal) ||
                   value.Contains("£", StringComparison.Ordinal);
        }

        public static bool IsPercentLike(string value)
        {
            return value.Contains("%", StringComparison.Ordinal) ||
                   Regex.IsMatch(value, @"^\s*\d+([.,]\d+)?\s*$");
        }

        public static bool IsDateLike(string value)
        {
            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out _) ||
                   DateTime.TryParse(value, CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out _);
        }

        public static bool TryParseDecimal(string value, out decimal number)
        {
            string cleaned = value
                .Replace("€", "", StringComparison.Ordinal)
                .Replace("$", "", StringComparison.Ordinal)
                .Replace("£", "", StringComparison.Ordinal)
                .Replace("%", "", StringComparison.Ordinal)
                .Trim();

            return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out number) ||
                   decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("de-DE"), out number) ||
                   decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out number);
        }
    }
}
