using System.Text.Json.Serialization;

namespace LinkedInKnowledgeMigrator.Models;

public class Taxonomy
{
    [JsonPropertyName("books")]
    public List<BookCategory> Books { get; set; } = new();
}

public class BookCategory
{
    [JsonPropertyName("book")]
    public string BookName { get; set; } = "";

    [JsonPropertyName("topics")]
    public List<Topic> Topics { get; set; } = new();
}

public class Topic
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("keywords")]
    public List<string> Keywords { get; set; } = new();
}
