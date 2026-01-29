using System;
using System.IO;
using System.Linq;
using System.Text.Json;

using LinkedInKnowledgeMigrator.Models;

namespace LinkedInKnowledgeMigrator.Services
{
    public class ClassificationService
    {
        private readonly Taxonomy _taxonomy;

        public ClassificationService(string taxonomyPath)
        {
            var json = File.ReadAllText(taxonomyPath);

            _taxonomy = JsonSerializer.Deserialize<Taxonomy>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new Taxonomy();
        }

        public ClassificationResult Classify(
            string? post,
            string? tags,
            string? link)
        {
            string text =
                $"{post} {tags} {link}"
                .ToLowerInvariant();

            var result = new ClassificationResult();

            int bestScore = 0;

            foreach (var book in _taxonomy.Books)
            {
                foreach (var topic in book.Topics)
                {
                    int score = 0;

                    foreach (var keyword in topic.Keywords)
                    {
                        if (string.IsNullOrWhiteSpace(keyword))
                            continue;

                        string k = keyword.ToLowerInvariant();

                        if (text.Contains($"#{k}"))
                            score += 5;

                        if (text.Contains(k))
                            score += 3;
                    }

                    if (score > 0)
                    {
                        result.RelatedTopics.Add(topic.Name);
                    }

                    if (score > bestScore)
                    {
                        bestScore = score;
                        result.Book = book.BookName;
                        result.PrimaryTopic = topic.Name;
                        result.Confidence = Math.Min(100, score * 10);
                    }
                }
            }

            // fallback
            if (bestScore == 0)
            {
                result.Book = "General Tech Reference";
                result.PrimaryTopic = "Uncategorized";
                result.Confidence = 0;
            }

            return result;
        }
    }
}
