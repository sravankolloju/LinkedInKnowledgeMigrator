using System.Text;

using Xceed.Document.NET;
using Xceed.Words.NET;

using LinkedInKnowledgeMigrator.Models;
using LinkedInKnowledgeMigrator.Configuration;

namespace LinkedInKnowledgeMigrator.Services;

public static class DocumentBuilder
{
    public static void Create(
        string docPath,
        string title,
        string content,
        AttachmentResult attachments,
        ClassificationResult classification)
    {
        var config = ConfigLoader.Current;
        var docDefaults = config.DocumentDefaults;

        // Create document using DocX
        using (var doc = DocX.Create(docPath))
        {
            // Set page margins (narrow layout)
            doc.MarginTop = (float)(docDefaults?.PageMarginTop ?? 0.5);
            doc.MarginBottom = (float)(docDefaults?.PageMarginBottom ?? 0.5);
            doc.MarginLeft = (float)(docDefaults?.PageMarginLeft ?? 1.0);
            doc.MarginRight = (float)(docDefaults?.PageMarginRight ?? 1.0);

            // Add title
            doc.InsertParagraph(title)
                .FontSize(docDefaults?.TitleFontSize ?? 24)
                .Bold()
                .SpacingAfter(docDefaults?.TitleSpacingAfter ?? 12);

            // Add metadata
            doc.InsertParagraph($"Category: {classification.Book}")
                .Bold()
                .SpacingAfter(6);

            doc.InsertParagraph($"Primary Topic: {classification.PrimaryTopic}")
                .Bold()
                .SpacingAfter(6);

            if (classification.RelatedTopics.Any())
            {
                doc.InsertParagraph($"Related Topics: {string.Join(", ", classification.RelatedTopics)}")
                    .SpacingAfter(6);
            }

            doc.InsertParagraph($"Confidence: {classification.Confidence}%")
                .SpacingAfter(docDefaults?.TitleSpacingAfter ?? 12);

            // Add separator
            doc.InsertParagraph(docDefaults?.Separator ?? "────────────────────────────")
                .SpacingAfter(docDefaults?.SeparatorSpacingAfter ?? 12);

            // Add content
            foreach (var line in CleanText(content).Split('\n'))
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    doc.InsertParagraph(line)
                        .SpacingAfter(docDefaults?.DefaultSpacingAfter ?? 6);
                }
            }

            // Add separator
            doc.InsertParagraph(docDefaults?.Separator ?? "────────────────────────────")
                .SpacingAfter(docDefaults?.SeparatorSpacingAfter ?? 12);

            // Add images section
            if (attachments.ImageFiles.Count > 0)
            {
                doc.InsertParagraph(docDefaults?.ImageSectionTitle ?? "Images")
                    .Bold()
                    .FontSize(docDefaults?.SectionHeaderFontSize ?? 14)
                    .SpacingAfter(docDefaults?.TitleSpacingAfter ?? 12);

                int imageIndex = 1;
                foreach (var imagePath in attachments.ImageFiles)
                {
                    if (System.IO.File.Exists(imagePath))
                    {
                        try
                        {
                            var fileInfo = new System.IO.FileInfo(imagePath);
                            long filesize = fileInfo.Length / 1024;
                            string filename = System.IO.Path.GetFileName(imagePath);

                            // Insert image
                            var picture = doc.AddImage(imagePath);
                            var paragraph = doc.InsertParagraph()
                                .AppendPicture(picture.CreatePicture(docDefaults?.ImageWidth ?? 400, docDefaults?.ImageHeight ?? 300));

                            // Add caption
                            doc.InsertParagraph($"[{filename} - {filesize} KB]")
                                .Italic()
                                .SpacingAfter(docDefaults?.TitleSpacingAfter ?? 12);

                            imageIndex++;
                        }
                        catch (Exception ex)
                        {
                            doc.InsertParagraph($"✗ {System.IO.Path.GetFileName(imagePath)} - Error: {ex.Message}")
                                .SpacingAfter(6);
                        }
                    }
                }
            }

            // Add PDFs section
            if (attachments.PdfFiles.Count > 0)
            {
                doc.InsertParagraph(docDefaults?.PdfSectionTitle ?? "PDFs")
                    .Bold()
                    .FontSize(docDefaults?.SectionHeaderFontSize ?? 14)
                    .SpacingAfter(docDefaults?.TitleSpacingAfter ?? 12);

                foreach (var pdfPath in attachments.PdfFiles)
                {
                    var fileInfo = new System.IO.FileInfo(pdfPath);
                    long filesize = fileInfo.Length / 1024;
                    doc.InsertParagraph($"→ {System.IO.Path.GetFileName(pdfPath)} ({filesize} KB) - {docDefaults?.AssetsFolderText ?? "See Assets folder"}")
                        .SpacingAfter(docDefaults?.DefaultSpacingAfter ?? 6);
                }
            }

            // Save document
            doc.Save();
        }
    }


    private static string CleanText(string input)
    {
        var sb = new StringBuilder();

        foreach (char c in input)
        {
            if (char.IsSurrogate(c)) continue;
            if (char.IsControl(c) && c != '\n') continue;

            sb.Append(c);
        }

        return sb.ToString();
    }
}
