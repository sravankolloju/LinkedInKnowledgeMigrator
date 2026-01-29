using System.Text;
using System.Text.RegularExpressions;

namespace LinkedInKnowledgeMigrator.Helpers
{
    public static class PathSanitizer
    {
        public static string Clean(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "Unknown";

            // Step 1: Remove all non-ASCII characters (emojis, Unicode, special fonts)
            string noUnicode = Regex.Replace(input, @"[^\u0000-\u007F]+", "");

            // Step 2: Remove invalid filename characters
            var invalidChars = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder();

            foreach (char c in noUnicode)
            {
                if (invalidChars.Contains(c))
                    continue;

                if (char.IsControl(c))
                    continue;

                sb.Append(c);
            }

            string cleaned = sb.ToString();

            // Step 3: Remove additional problematic characters
            cleaned = Regex.Replace(cleaned, @"[&@#\$%\*\?\""\<\>\|`~]", "");
            cleaned = cleaned
                .Replace(":", "")
                .Replace(";", "")
                .Replace("'", "");

            // Step 4: Normalize multiple spaces to single space
            cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();

            // Step 5: Ensure result is not empty
            return string.IsNullOrWhiteSpace(cleaned) ? "Unknown" : cleaned;
        }
    }
}
