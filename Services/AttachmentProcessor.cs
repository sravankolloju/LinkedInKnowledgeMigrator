namespace LinkedInKnowledgeMigrator.Services;

using LinkedInKnowledgeMigrator.Configuration;

public class AttachmentResult
{
    public List<string> ImageFiles { get; set; } = new();
    public List<string> PdfFiles { get; set; } = new();
}

public static class AttachmentProcessor
{
    public static async Task<AttachmentResult> Process(
        string? imageField,
        string? documentField,
        string assetFolder)
    {
        Directory.CreateDirectory(assetFolder);

        var result = new AttachmentResult();
        var urls = new List<string>();
        var config = ConfigLoader.Current;

        urls.AddRange(SplitUrls(imageField));
        urls.AddRange(SplitUrls(documentField));

        using var client = new HttpClient();
        int imgIndex = 1;

        foreach (var url in urls)
        {
            if (!Uri.IsWellFormedUriString(url, UriKind.Absolute))
                continue;

            try
            {
                var bytes = await client.GetByteArrayAsync(url);
                var ext = GetExtension(url);

                string imagePrefix = config.FileNaming?.ImageFilePrefix ?? "img_";
                string pdfPrefix = config.FileNaming?.PdfFilePrefix ?? "doc_";

                string name =
                    ext == ".pdf"
                        ? $"{pdfPrefix}{DateTime.Now.Ticks}.pdf"
                        : $"{imagePrefix}{imgIndex++}{ext}";

                var path = Path.Combine(assetFolder, name);
                await File.WriteAllBytesAsync(path, bytes);

                if (ext == ".pdf")
                    result.PdfFiles.Add(path);
                else
                    result.ImageFiles.Add(path);
            }
            catch
            {
                // never fail post
            }
        }

        return result;
    }

    private static IEnumerable<string> SplitUrls(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Enumerable.Empty<string>();

        return value.Split(
            new[] { ",", "|", ";", "\n", "\r" },
            StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim());
    }

    private static string GetExtension(string url)
    {
        try
        {
            var ext = Path.GetExtension(new Uri(url).AbsolutePath);
            return string.IsNullOrEmpty(ext) ? ".jpg" : ext.ToLower();
        }
        catch
        {
            return ".jpg";
        }
    }
}
