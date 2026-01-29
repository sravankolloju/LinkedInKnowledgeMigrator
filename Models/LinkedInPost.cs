namespace LinkedInKnowledgeMigrator.Models;

public class LinkedInPost
{
    public int RowNumber { get; set; }

    public string? Post { get; set; }
    public string? PostLink { get; set; }
    public string? Author { get; set; }
    public string? PostPostedAt { get; set; }

    public string? Tags { get; set; }

    public string? PostImage { get; set; }
    public string? PostVideo { get; set; }
    public string? PostDocument { get; set; }

    public string? AppImportedTime { get; set; }
    public string? CreatedAt { get; set; }

    public bool Processed { get; set; }
    public string? SystemStatus { get; set; }
    public string? RetryStatus { get; set; }
}
