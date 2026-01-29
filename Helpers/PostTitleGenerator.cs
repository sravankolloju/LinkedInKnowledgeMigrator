using System.Text.RegularExpressions;

namespace LinkedInKnowledgeMigrator.Helpers
{
    public static class PostTitleGenerator
    {
        public static string Generate(string? post)
        {
            if (string.IsNullOrWhiteSpace(post))
                return "LinkedIn_Post";

            // 1️⃣ Take only first line or sentence
            string title = post
                .Split(new[] { '\n', '.', '!' }, 2)[0];

            // 2️⃣ Remove URLs
            title = Regex.Replace(title, @"http\S+", "");

            // 3️⃣ Remove emojis & symbols
            title = Regex.Replace(title, @"[^\u0000-\u007F]+", "");

            // 4️⃣ Remove special characters
            title = Regex.Replace(title, @"[^a-zA-Z0-9\s\-]", "");

            // 5️⃣ Normalize spaces
            title = Regex.Replace(title, @"\s+", " ").Trim();

            // 6️⃣ Hard limit
            if (title.Length > 80)
                title = title.Substring(0, 80).Trim();

            return string.IsNullOrWhiteSpace(title)
                ? "LinkedIn_Post"
                : title;
        }
    }
}
