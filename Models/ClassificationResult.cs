namespace LinkedInKnowledgeMigrator.Models;

public class ClassificationResult
{
    public string Book { get; set; } = "General Tech Reference";
    public string PrimaryTopic { get; set; } = "Uncategorized";

    public List<string> RelatedTopics { get; set; } = new();

    public int Confidence { get; set; }
}
