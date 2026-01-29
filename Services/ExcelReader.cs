using ClosedXML.Excel;
using LinkedInKnowledgeMigrator.Models;

namespace LinkedInKnowledgeMigrator.Services;

public static class ExcelReader
{
    public static List<LinkedInPost> Read(string path)
    {
        var list = new List<LinkedInPost>();

        using var wb = new XLWorkbook(path);
        var ws = wb.Worksheet(1);

        var header = ws.Row(1)
            .Cells()
            .Select((c, i) => new { Name = c.GetString(), Index = i + 1 })
            .ToDictionary(x => x.Name, x => x.Index);

        int row = 2;

        while (!ws.Row(row).IsEmpty())
        {
            string Get(string col) =>
                header.ContainsKey(col)
                    ? ws.Row(row).Cell(header[col]).GetString()
                    : "";

            list.Add(new LinkedInPost
            {
                RowNumber = row,
                Post = Get("Post"),
                PostLink = Get("Post Link"),
                Author = Get("Author"),
                PostPostedAt = Get("Post Posted at"),
                Tags = Get("Tags"),
                PostImage = Get("Post Image"),
                PostVideo = Get("Post Video"),
                PostDocument = Get("Post Document"),
                AppImportedTime = Get("App Imported Time"),
                CreatedAt = Get("Created at"),
                Processed = Get("Processed") == "YES",
                SystemStatus = Get("System Status"),
                RetryStatus = Get("Retry Status")
            });

            row++;
        }

        return list;
    }
}
