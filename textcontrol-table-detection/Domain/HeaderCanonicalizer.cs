using System.Text.RegularExpressions;

namespace TextControl.TableDetection.Domain
{
    /// <summary>
    /// Automatically generates canonical header names from raw text.
    /// </summary>
    public static class HeaderCanonicalizer
    {
        /// <summary>
        /// Converts header text to a canonical snake_case identifier.
        /// Example: "Exposure EUR" -> "exposure_eur"
        /// Example: "Market Value (€)" -> "market_value_eur"
        /// </summary>
        public static string Canonicalize(string headerText)
        {
            if (string.IsNullOrWhiteSpace(headerText))
                return "column";

            string normalized = headerText.ToLowerInvariant().Trim();

            // Replace currency symbols with their names
            normalized = normalized.Replace("€", "eur");
            normalized = normalized.Replace("$", "usd");
            normalized = normalized.Replace("£", "gbp");
            normalized = normalized.Replace("¥", "jpy");

            // Replace percent symbol
            normalized = normalized.Replace("%", "percent");

            // Remove parentheses, brackets, quotes
            normalized = Regex.Replace(normalized, @"[()[\]{}'\""]", " ");

            // Replace any non-alphanumeric characters with underscores
            normalized = Regex.Replace(normalized, @"[^\p{L}\p{Nd}]+", "_");

            // Remove leading/trailing underscores
            normalized = normalized.Trim('_');

            // Collapse multiple underscores into one
            normalized = Regex.Replace(normalized, @"_+", "_");

            return string.IsNullOrEmpty(normalized) ? "column" : normalized;
        }

        /// <summary>
        /// Applies domain-specific synonym mapping after canonicalization.
        /// </summary>
        public static string ApplySynonym(string canonicalName, IDomainConfiguration domain)
        {
            // First check if there's a direct synonym match
            if (domain.HeaderSynonyms.TryGetValue(canonicalName, out string? synonym))
                return synonym;

            // Check if any known synonym key matches
            foreach (var kvp in domain.HeaderSynonyms)
            {
                string key = Canonicalize(kvp.Key);
                if (key == canonicalName)
                    return kvp.Value;
            }

            return canonicalName;
        }
    }
}
