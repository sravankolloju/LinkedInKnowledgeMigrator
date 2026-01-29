using System.Text;
using System.Text.RegularExpressions;

namespace LinkedInKnowledgeMigrator.Helpers
{
    public static class FileHelper
    {
        public static string SafeName(string input, int maxLength = 100)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "Post";

            // Step 1: Remove all non-ASCII characters (emojis, Unicode, special fonts)
            string noUnicode = Regex.Replace(input, @"[^\u0000-\u007F]+", "");

            // Step 2: Remove invalid file name characters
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

            // Step 3: Replace problematic characters with safe alternatives
            cleaned = Regex.Replace(cleaned, @"[&@#\$%\*\?\""\<\>\|`~]", "");
            cleaned = cleaned
                .Replace(":", "")
                .Replace(";", "")
                .Replace("'", "")
                .Replace("\\", "")
                .Replace("/", "");

            // Step 4: Remove multiple spaces and trim
            cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();

            // Step 5: Prevent long path issues with configurable max length
            if (cleaned.Length > maxLength)
                cleaned = cleaned.Substring(0, maxLength).TrimEnd();

            // Step 6: Ensure we have a valid result
            return string.IsNullOrWhiteSpace(cleaned) ? "Post" : cleaned;
        }
    }
}
